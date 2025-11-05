//using BusinessLayer.DTOs.Schedule.AvailabilityBlock;
//using BusinessLayer.Service.Interface.IScheduleService;
//using DataLayer.Entities;
//using DataLayer.Repositories.GenericType.Abstraction;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace BusinessLayer.Service.ScheduleService
//{
//    public class AvailabilityBlockService : IAvailabilityBlockService
//    {
//        // Inject các repository cần thiết
//        private readonly IGenericRepository<AvailabilityBlock> _availabilityBlockRepository;
//        private readonly IGenericRepository<ScheduleEntry> _scheduleEntryRepository;
//        private readonly IGenericRepository<TutorProfile> _tutorRepository; // Check TutorId
//        private readonly TpeduContext _context;

//        public AvailabilityBlockService(
//            IGenericRepository<AvailabilityBlock> availabilityBlockRepository,
//            IGenericRepository<ScheduleEntry> scheduleEntryRepository,
//            IGenericRepository<TutorProfile> tutorRepository,
//            TpeduContext context)
//        {
//            _availabilityBlockRepository = availabilityBlockRepository;
//            _scheduleEntryRepository = scheduleEntryRepository;
//            _tutorRepository = tutorRepository;
//            _context = context;
//        }

//        public async Task<List<AvailabilityBlockDto>> CreateBlockAsync(string tutorId, CreateAvailabilityBlockDto dto)
//        {
//            // --- Input Validation ---
//            if (dto.EndTime <= dto.StartTime)
//            {
//                throw new ArgumentException("End time must be after start time.");
//            }
//            if (string.IsNullOrWhiteSpace(dto.Title))
//            {
//                throw new ArgumentException("Title cannot be empty.");
//            }
//            // Validate TutorId exists using repository
//            var tutorExists = await _tutorRepository.GetByIdAsync(tutorId);
//            if (tutorExists == null || tutorExists.DeletedAt != null) // Kiểm tra cả soft delete
//            {
//                throw new ArgumentException($"Tutor with ID {tutorId} not found or is deleted.");
//            }

//            var createdBlocks = new List<AvailabilityBlock>();
//            var correspondingScheduleEntries = new List<ScheduleEntry>();

//            // --- Logic for Recurring vs Single Block ---
//            if (dto.RecurrenceRule != null && dto.RecurrenceRule.Frequency == "Weekly" && dto.RecurrenceRule.DaysOfWeek.Any())
//            {
//                // **Recurring Block Logic**
//                var occurrences = CalculateWeeklyOccurrences(dto.StartTime, dto.EndTime, dto.RecurrenceRule);

//                foreach (var occ in occurrences)
//                {
//                    // New Entity (Id will assign to constructor of BaseEntity)
//                    var newBlock = new AvailabilityBlock
//                    {
//                        TutorId = tutorId,
//                        Title = dto.Title,
//                        StartTime = occ.StartTimeUtc,
//                        EndTime = occ.EndTimeUtc,
//                        Notes = dto.Notes
//                    };
//                    createdBlocks.Add(newBlock);

//                    var newEntry = new ScheduleEntry
//                    {
//                        TutorId = tutorId,
//                        StartTime = occ.StartTimeUtc,
//                        EndTime = occ.EndTimeUtc,
//                        EntryType = "BLOCK",
//                        BlockId = newBlock.Id, // Take GUId
//                        LessonId = null
//                    };
//                    correspondingScheduleEntries.Add(newEntry);
//                }
//            }
//            else
//            {
//                // **Single Block Logic**
//                var newBlock = new AvailabilityBlock
//                {
//                    TutorId = tutorId,
//                    Title = dto.Title,
//                    StartTime = dto.StartTime.ToUniversalTime(),
//                    EndTime = dto.EndTime.ToUniversalTime(),
//                    Notes = dto.Notes
//                };
//                createdBlocks.Add(newBlock);

//                var newEntry = new ScheduleEntry
//                {
//                    TutorId = tutorId,
//                    StartTime = newBlock.StartTime,
//                    EndTime = newBlock.EndTime,
//                    EntryType = "BLOCK",
//                    BlockId = newBlock.Id, // Take GUId
//                    LessonId = null
//                };
//                correspondingScheduleEntries.Add(newEntry);
//            }

//            if (!createdBlocks.Any())
//            {
//                throw new ArgumentException("No valid block occurrences could be generated.");
//            }

//            // --- Check for Conflicts BEFORE Saving ---
//            var slotsToCheck = correspondingScheduleEntries.Select(e => new { e.StartTime, e.EndTime }).ToList();

//            // Use _context to check, GenericRepository dont have AnyAsync or Where
//            var minStartTime = slotsToCheck.Min(s => s.StartTime);
//            var maxEndTime = slotsToCheck.Max(s => s.EndTime);

//            // Find the short of time
//            var existingEntriesInRange = await _context.ScheduleEntries
//                .Where(se => se.TutorId == tutorId &&
//                             se.DeletedAt == null &&
//                             se.StartTime < maxEndTime && // Logic Overlap
//                             se.EndTime > minStartTime)
//                .Select(se => new { se.StartTime, se.EndTime })
//                .ToListAsync(); // <-- Load to client

//            // Load all entry happen in this short of time
//            var hasConflict = slotsToCheck.Any(newSlot =>
//                existingEntriesInRange.Any(existingSlot =>
//                    newSlot.StartTime < existingSlot.EndTime && // Logic Overlap chuẩn
//                    newSlot.EndTime > existingSlot.StartTime
//                )
//            );

//            // Compare 2 list
//            if (hasConflict)
//            {
//                // (Optional) Tìm slot gây xung đột đầu tiên để báo lỗi rõ ràng
//                var firstConflictSlot = slotsToCheck.First(newSlot =>
//                    existingEntriesInRange.Any(existingSlot =>
//                        newSlot.StartTime < existingSlot.EndTime &&
//                        newSlot.EndTime > existingSlot.StartTime
//                    )
//                );

//                throw new InvalidOperationException($"Scheduling conflict detected. The time slot starting at {firstConflictSlot.StartTime.ToLocalTime()} overlaps with an existing entry.");
//            }

//            // --- Save to Database (Single Transaction using DbContext) ---
//            // 1. Tạo một "chiến lược" (strategy)
//            var executionStrategy = _context.Database.CreateExecutionStrategy();

//            // 2. Bọc toàn bộ logic Save trong .ExecuteAsync()
//            return await executionStrategy.ExecuteAsync(async () =>
//            {
//                // Bỏ: using var transaction = await _context.Database.BeginTransactionAsync();
//                // (EF Core 6+ với SaveChangesAsync() sẽ tự động dùng transaction 
//                // khi có nhiều thay đổi. Nếu bạn muốn chắc chắn hơn, bạn có thể 
//                // tự tạo transaction BÊN TRONG khối này, nhưng thường là không cần thiết
//                // cho các thao tác AddRange đơn giản.)

//                // (Nếu bạn vẫn muốn transaction thủ công bên trong strategy, 
//                // hãy dùng: await using var transaction = await _context.Database.BeginTransactionAsync();)

//                try
//                {
//                    await _context.AvailabilityBlocks.AddRangeAsync(createdBlocks);
//                    await _context.ScheduleEntries.AddRangeAsync(correspondingScheduleEntries);

//                    await _context.SaveChangesAsync();
//                    // Bỏ: await transaction.CommitAsync(); 

//                    return createdBlocks.Select(MapToDto).ToList();
//                }
//                catch (DbUpdateException ex)
//                {
//                    // Bỏ: await transaction.RollbackAsync();
//                    Console.WriteLine($"Database update error: {ex.InnerException?.Message ?? ex.Message}");
//                    if (ex.InnerException?.Message.Contains("UQ_ScheduleEntry_Tutor_StartTime") ?? false)
//                    {
//                        throw new InvalidOperationException("A scheduling conflict occurred while saving (database constraint). Please try again.", ex);
//                    }
//                    throw;
//                }
//                catch (Exception ex)
//                {
//                    // Bỏ: await transaction.RollbackAsync(); 
//                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
//                    throw;
//                }
//            });
//        }

//        public async Task<IEnumerable<AvailabilityBlockDto>> GetBlocksByTutorAsync(string tutorId, DateTime startDate, DateTime endDate)
//        {
//            var startUtc = startDate.Date.ToUniversalTime();
//            var endUtc = endDate.Date.AddDays(1).ToUniversalTime();

//            // Dùng GenericRepository để lấy dữ liệu
//            var blocks = await _availabilityBlockRepository.GetAllAsync(
//                filter: b => b.TutorId == tutorId &&
//                             b.DeletedAt == null &&
//                             b.StartTime < endUtc &&
//                             b.EndTime > startUtc,
//                includes: query => query.OrderBy(b => b.StartTime) // Thêm OrderBy nếu cần
//            );

//            return blocks.Select(MapToDto);
//        }

//        public async Task<AvailabilityBlockDto> UpdateBlockAsync(string blockId, string tutorId, UpdateAvailabilityBlockDto dto)
//        {
//            // Input Validation
//            if (dto.EndTime <= dto.StartTime)
//            {
//                throw new ArgumentException("End time must be after start time.");
//            }

//            // Find entry and its associated block
//            var scheduleEntry = await _context.ScheduleEntries
//                                        .Include(se => se.Block)
//                                        .FirstOrDefaultAsync(se => se.BlockId == blockId &&
//                                                                    se.TutorId == tutorId &&
//                                                                    se.EntryType == "BLOCK" &&
//                                                                    se.DeletedAt == null &&
//                                                                    se.Block != null && se.Block.DeletedAt == null);
//            if (scheduleEntry == null)
//            {
//                throw new KeyNotFoundException("Cannot find the block or it doesn't belong to the tutor");
//            }

//            var blockToUpdate = scheduleEntry.Block;
//            var newStartTime = dto.StartTime.ToUniversalTime();
//            var newEndTime = dto.EndTime.ToUniversalTime();

//            // Conflict Check
//            // Only check if time has changed
//            if (blockToUpdate.StartTime != newStartTime || blockToUpdate.EndTime != newEndTime)
//            {
//                // Check for conflicts with other entries
//                var hasConflict = await _context.ScheduleEntries
//                    .AnyAsync(se => se.TutorId == tutorId &&
//                                     se.DeletedAt == null &&
//                                     se.Id != scheduleEntry.Id && // <-- Exclude self
//                                     se.StartTime < newEndTime &&   // Overlap logic
//                                     se.EndTime > newStartTime);

//                if (hasConflict)
//                {
//                    throw new InvalidOperationException($"Scheduling conflict detected for the new time slot.");
//                }
//            }

//            // Update and Save
//            var executionStrategy = _context.Database.CreateExecutionStrategy();

//            return await executionStrategy.ExecuteAsync(async () =>
//            {
//                // Bỏ: using var transaction = await _context.Database.BeginTransactionAsync();
//                try
//                {
//                    blockToUpdate.Title = dto.Title;
//                    blockToUpdate.Notes = dto.Notes;
//                    blockToUpdate.StartTime = newStartTime;
//                    blockToUpdate.EndTime = newEndTime;
//                    scheduleEntry.StartTime = newStartTime;
//                    scheduleEntry.EndTime = newEndTime;

//                    await _context.SaveChangesAsync();
//                    // Bỏ: await transaction.CommitAsync();

//                    return MapToDto(blockToUpdate);
//                }
//                catch (Exception ex)
//                {
//                    // Bỏ: await transaction.RollbackAsync();
//                    Console.WriteLine($"Error updating block {blockId}: {ex.Message}");
//                    throw;
//                }
//            });
//        }

//        public async Task<bool> DeleteBlockAsync(string blockId, string tutorId)
//        {
//            // _context for Include and search
//            var scheduleEntry = await _context.ScheduleEntries
//                                      .Include(se => se.Block)
//                                      .FirstOrDefaultAsync(se => se.BlockId == blockId &&
//                                                                  se.TutorId == tutorId &&
//                                                                  se.EntryType == "BLOCK" &&
//                                                                  se.DeletedAt == null && // Delete entry not been deleted
//                                                                  se.Block != null && se.Block.DeletedAt == null); // Delete block not been deleted

//            if (scheduleEntry == null)
//            {
//                throw new KeyNotFoundException("Cannot find the block or it doesn't belong to the tutor");
//            }

//            var executionStrategy = _context.Database.CreateExecutionStrategy();

//            return await executionStrategy.ExecuteAsync(async () =>
//            {
//                try
//                {
//                    Console.WriteLine($"DEBUG: Inside ExecuteAsync for BlockID={blockId}. Attempting Remove..."); // Log trước Remove
//                    _context.ScheduleEntries.Remove(scheduleEntry);
//                    _context.AvailabilityBlocks.Remove(scheduleEntry.Block);
//                    Console.WriteLine($"DEBUG: Remove called. Attempting SaveChangesAsync..."); // Log trước SaveChanges
//                    await _context.SaveChangesAsync();
//                    Console.WriteLine($"DEBUG: SaveChangesAsync successful."); // Log sau SaveChanges
//                    return true;
//                }
//                catch (Exception ex)
//                {
//                    // Log lỗi cụ thể bên trong ExecuteAsync
//                    Console.WriteLine($"ERROR inside ExecuteAsync for block {blockId}: {ex.Message} --- InnerException: {ex.InnerException?.Message}");
//                    return false; // Trả về false như cũ
//                }
//            });
//        }

//        // --- Helper Methods ---
//        private AvailabilityBlockDto MapToDto(AvailabilityBlock block)
//        {
//            return new AvailabilityBlockDto
//            {
//                Id = block.Id,
//                TutorId = block.TutorId,
//                Title = block.Title,
//                StartTime = block.StartTime, // Keep as UTC or convert to local as needed for API
//                EndTime = block.EndTime,   // Keep as UTC or convert to local as needed for API
//                Notes = block.Notes,
//                CreatedAt = block.CreatedAt,
//                UpdatedAt = block.UpdatedAt
//            };
//        }
//        private List<(DateTime StartTimeUtc, DateTime EndTimeUtc)> CalculateWeeklyOccurrences(DateTime initialStartTime, DateTime initialEndTime, RecurrenceRuleDto rule)
//        {
//            var occurrences = new List<(DateTime StartTimeUtc, DateTime EndTimeUtc)>();
//            var currentTime = initialStartTime.Date; // Start from the date part
//            var duration = initialEndTime - initialStartTime; // Calculate the duration

//            while (currentTime.Date <= rule.UntilDate.Date)
//            {
//                // Check if the current day's DayOfWeek is in the rule
//                if (rule.DaysOfWeek.Contains(currentTime.DayOfWeek))
//                {
//                    // Calculate the specific Start and End times for this occurrence
//                    var occurrenceStart = currentTime.Add(initialStartTime.TimeOfDay).ToUniversalTime();
//                    var occurrenceEnd = occurrenceStart.Add(duration); // Add duration to UTC start time

//                    // Only add if the occurrence start is not in the past relative to the initial request
//                    if (occurrenceStart >= initialStartTime.ToUniversalTime())
//                    {
//                        occurrences.Add((occurrenceStart, occurrenceEnd));
//                    }
//                }
//                currentTime = currentTime.AddDays(1); // Move to the next day
//            }
//            return occurrences;
//        }
//    }

//}
