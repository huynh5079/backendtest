using BusinessLayer.DTOs.Schedule.AvailabilityBlock;
using BusinessLayer.Service.Interface.IScheduleService;
using DataLayer.Entities;
using DataLayer.Enum;
using DataLayer.Repositories.Abstraction.Schedule;
using DataLayer.Repositories.GenericType.Abstraction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service.ScheduleService
{
    public class AvailabilityBlockService : IAvailabilityBlockService
    {
        // Inject các repository cần thiết
        private readonly IScheduleUnitOfWork _uow;
        private readonly TpeduContext _context;

        public AvailabilityBlockService(
            IScheduleUnitOfWork uow,
            TpeduContext context)
        {
            _uow = uow;
            _context = context;
        }

        public async Task<List<AvailabilityBlockDto>> CreateBlockAsync(string tutorId, CreateAvailabilityBlockDto dto)
        {
            // Logic này PHẢI là một transaction
            var executionStrategy = _context.Database.CreateExecutionStrategy();

            var createdBlock = new AvailabilityBlock();

            await executionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // 1. Tạo AvailabilityBlock (Template)
                    var newBlock = new AvailabilityBlock
                    {
                        Id = Guid.NewGuid().ToString(),
                        TutorId = tutorId,
                        Title = dto.Title,
                        StartTime = dto.StartTime,
                        EndTime = dto.EndTime,
                        Notes = dto.Notes
                    };

                    // Dùng repo đã "che" (không save)
                    await _uow.AvailabilityBlocks.CreateAsync(newBlock);
                    createdBlock = newBlock; // Gán để trả về sau

                    // 2. Kiểm tra RecurrenceRule
                    if (dto.RecurrenceRule == null)
                    {
                        // Nếu không có RecurrenceRule, DTO này không hợp lệ vì không có ngày cụ thể
                        throw new InvalidOperationException("RecurrenceRule là bắt buộc khi tạo một block mới.");
                    }

                    // 3. Tính toán các ngày lặp lại (ScheduleEntry)
                    var occurrences = CalculateOccurrences(
                        dto.StartTime,
                        dto.EndTime,
                        dto.RecurrenceRule
                    );

                    if (!occurrences.Any())
                    {
                        throw new InvalidOperationException("Recurrence rule không tạo ra bất kỳ lịch trống nào.");
                    }

                    // 4. Tạo ScheduleEntry (Instances)
                    var entriesToCreate = new List<ScheduleEntry>();
                    foreach (var (start, end) in occurrences)
                    {
                        entriesToCreate.Add(new ScheduleEntry
                        {
                            Id = Guid.NewGuid().ToString(),
                            TutorId = tutorId,
                            StartTime = start.ToUniversalTime(), // Luôn lưu UTC
                            EndTime = end.ToUniversalTime(),   // Luôn lưu UTC
                            EntryType = EntryType.BLOCK,
                            BlockId = newBlock.Id, // Liên kết với template
                            LessonId = null
                        });
                    }

                    // Thêm hàng loạt (dùng context vì UoW không có AddRangeAsync)
                    await _context.ScheduleEntries.AddRangeAsync(entriesToCreate);

                    // 5. Save 1 lần
                    await _uow.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw; // Ném lỗi để ExecutionStrategy biết và retry (nếu có thể)
                }
            });

            // Trả về DTO của template vừa tạo
            return new List<AvailabilityBlockDto> { MapToDto(createdBlock) };
        }

        public async Task<bool> DeleteBlockAsync(string blockId, string tutorId)
        {
            // Logic này PHẢI là một transaction
            var executionStrategy = _context.Database.CreateExecutionStrategy();
            var success = false;

            await executionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // 1. Tìm AvailabilityBlock (Template)
                    var block = await _uow.AvailabilityBlocks.GetAsync(b => b.Id == blockId && b.TutorId == tutorId);

                    if (block == null)
                    {
                        // Không tìm thấy block hoặc không đúng chủ sở hữu
                        success = false;
                        await transaction.RollbackAsync(); // Vẫn rollback (dù không cần)
                        return; // Thoát khỏi lambda
                    }

                    // 2. Tìm tất cả ScheduleEntry (Instances) liên quan
                    var entries = await _uow.ScheduleEntries.GetAllAsync(
                        se => se.BlockId == blockId && se.TutorId == tutorId
                    );

                    // 3. Xóa tất cả (dùng context để RemoveRange)
                    if (entries.Any())
                    {
                        _context.ScheduleEntries.RemoveRange(entries);
                    }

                    // 4. Xóa chính template (dùng context)
                    _context.AvailabilityBlocks.Remove(block);

                    // 5. Save 1 lần
                    await _uow.SaveChangesAsync();
                    await transaction.CommitAsync();
                    success = true;
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });

            return success;
        }

        public async Task<IEnumerable<AvailabilityBlockDto>> GetBlocksByTutorAsync(string tutorId, DateTime startDate, DateTime endDate)
        {
            // Chuyển sang UTC để query
            var startUtc = startDate.ToUniversalTime();
            var endUtc = endDate.ToUniversalTime();

            // Lấy các ScheduleEntry (Instances)
            var entries = await _uow.ScheduleEntries.GetAllAsync(
                filter: se => se.TutorId == tutorId &&
                              se.EntryType == EntryType.BLOCK &&
                              se.StartTime < endUtc && // Query chồng chéo
                              se.EndTime > startUtc,
                includes: query => query.Include(se => se.Block) // Join Bảng AvailabilityBlock
            );

            // Lấy các template (AvailabilityBlock) duy nhất từ các entry
            var blocks = entries
                .Where(se => se.Block != null)
                .Select(se => se.Block!)
                .DistinctBy(b => b.Id);

            return blocks.Select(MapToDto);
        }

        public async Task<AvailabilityBlockDto> UpdateBlockAsync(string blockId, string tutorId, UpdateAvailabilityBlockDto dto)
        {
            var block = await _uow.AvailabilityBlocks.GetAsync(b => b.Id == blockId && b.TutorId == tutorId);

            if (block == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy block với ID '{blockId}' hoặc bạn không có quyền.");
            }

            // Cập nhật template
            block.Title = dto.Title;
            block.Notes = dto.Notes;
            block.StartTime = dto.StartTime;
            block.EndTime = dto.EndTime;

            // Dùng repo đã "che" (không save)
            await _uow.AvailabilityBlocks.UpdateAsync(block);

            // Save 1 lần
            await _uow.SaveChangesAsync();

            return MapToDto(block);
        }

        private List<(DateTime StartTime, DateTime EndTime)> CalculateOccurrences(
            TimeSpan startTime,
            TimeSpan endTime,
            RecurrenceRuleDto rule)
        {
            var occurrences = new List<(DateTime, DateTime)>();
            // Bắt đầu từ hôm nay. (Giả sử logic là từ hôm nay đến UntilDate)
            var currentDate = DateTime.Today;
            var untilDate = rule.UntilDate.Date;

            // Validate logic lặp
            if (!rule.DaysOfWeek.Any() || rule.Frequency.Equals("Weekly", StringComparison.OrdinalIgnoreCase))
            {
                while (currentDate.Date <= untilDate)
                {
                    if (rule.DaysOfWeek.Contains(currentDate.DayOfWeek))
                    {
                        var occurrenceStart = currentDate.Date.Add(startTime);
                        var occurrenceEnd = currentDate.Date.Add(endTime);
                        occurrences.Add((occurrenceStart, occurrenceEnd));
                    }
                    currentDate = currentDate.AddDays(1);
                }
            }
            // (Bạn có thể thêm logic cho "Daily" ở đây nếu cần)

            return occurrences;
        }

        // --- Helper Methods ---
        private AvailabilityBlockDto MapToDto(AvailabilityBlock block)
        {
            return new AvailabilityBlockDto
            {
                Id = block.Id,
                TutorId = block.TutorId,
                Title = block.Title,
                StartTime = block.StartTime, // Keep as UTC or convert to local as needed for API
                EndTime = block.EndTime,   // Keep as UTC or convert to local as needed for API
                Notes = block.Notes,
                CreatedAt = block.CreatedAt,
                UpdatedAt = block.UpdatedAt
            };
        }
    }
}
