using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Entities;

public partial class TpeduContext : DbContext
{
    public TpeduContext()
    {
    }

    public TpeduContext(DbContextOptions<TpeduContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<ClassRequest> ClassRequests { get; set; }

    public virtual DbSet<ClassSchedule> ClassSchedules { get; set; }

    public virtual DbSet<EducationLevel> EducationLevels { get; set; }

    public virtual DbSet<Enrollment> Enrollments { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public virtual DbSet<LearningMaterial> LearningMaterials { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<Media> Media { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<ParentProfile> ParentProfiles { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<StudentProfile> StudentProfiles { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<TutorProfile> TutorProfiles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Wallet> Wallets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Class__CB1927C08608731F");

            entity.ToTable("Class");

            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Price).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Status).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.EducationLevel).WithMany(p => p.Classes)
                .HasForeignKey(d => d.EducationLevelId)
                .HasConstraintName("FK__Class__Education__09A971A2");

            entity.HasOne(d => d.Subject).WithMany(p => p.Classes)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK__Class__SubjectId__08B54D69");

            entity.HasOne(d => d.Tutor).WithMany(p => p.Classes)
                .HasForeignKey(d => d.TutorId)
                .HasConstraintName("FK__Class__TutorId__07C12930");
        });

        modelBuilder.Entity<ClassRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ClassReq__33A8517A858CC078");

            entity.ToTable("ClassRequest");

            entity.Property(e => e.Budget).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Schedule).HasColumnType("text");
            entity.Property(e => e.Status).HasMaxLength(255);

            entity.HasOne(d => d.Student).WithMany(p => p.ClassRequests)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__ClassRequ__Stude__0A9D95DB");

            entity.HasOne(d => d.Subject).WithMany(p => p.ClassRequests)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK__ClassRequ__Subje__0C85DE4D");

            entity.HasOne(d => d.Tutor).WithMany(p => p.ClassRequests)
                .HasForeignKey(d => d.TutorId)
                .HasConstraintName("FK__ClassRequ__Tutor__0B91BA14");
            entity.HasOne(d => d.EducationLevel).WithMany(p => p.ClassRequests)
                .HasForeignKey(d => d.EducationLevelId);
        });

        modelBuilder.Entity<ClassSchedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ClassSch__9C8A5B499DE41F20");

            entity.ToTable("ClassSchedule");

            entity.Property(e => e.DayOfWeek).HasMaxLength(255);
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.LessonDate).HasColumnType("datetime");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.TimeSlot).HasMaxLength(255);

            entity.HasOne(d => d.Class).WithMany(p => p.ClassSchedules)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK__ClassSche__Class__0E6E26BF");
        });

        modelBuilder.Entity<EducationLevel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Educatio__6F6237CDB26778B5");

            entity.ToTable("EducationLevel");

            entity.Property(e => e.LevelName).HasMaxLength(255);
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Enrollme__7F68771B028A69C4");

            entity.ToTable("Enrollment");

            entity.Property(e => e.EnrolledAt).HasColumnType("datetime");
            entity.Property(e => e.PaymentStatus).HasMaxLength(255);
            entity.Property(e => e.TimeSlot).HasMaxLength(255);

            entity.HasOne(d => d.Class).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK__Enrollmen__Class__0F624AF8");

            entity.HasOne(d => d.Student).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__Enrollmen__Stude__10566F31");
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Feedback__6A4BEDD6F1A4F2BB");

            entity.ToTable("Feedback");

            entity.Property(e => e.Comment).HasColumnType("text");

            entity.HasOne(d => d.FromUser).WithMany(p => p.FeedbackFromUsers)
                .HasForeignKey(d => d.FromUserId)
                .HasConstraintName("FK__Feedback__FromUs__1332DBDC");

            entity.HasOne(d => d.Lesson).WithMany(p => p.Feedbacks)
                .HasForeignKey(d => d.LessonId)
                .HasConstraintName("FK__Feedback__Lesson__151B244E");

            entity.HasOne(d => d.ToUser).WithMany(p => p.FeedbackToUsers)
                .HasForeignKey(d => d.ToUserId)
                .HasConstraintName("FK__Feedback__ToUser__14270015");
        });

        modelBuilder.Entity<LearningMaterial>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Learning__C50610F7D00FA71A");

            entity.ToTable("LearningMaterial");

            entity.Property(e => e.FileUrl).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.Type).HasMaxLength(255);

            entity.HasOne(d => d.Class).WithMany(p => p.LearningMaterials)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK__LearningM__Class__123EB7A3");
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Lesson__B084ACD0B892D310");

            entity.ToTable("Lesson");

            entity.Property(e => e.ScheduledTime).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(255);

            entity.HasOne(d => d.Class).WithMany(p => p.Lessons)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK__Lesson__ClassId__0D7A0286");
        });

        modelBuilder.Entity<Media>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Media__B2C2B5CF88789472");

            entity.Property(e => e.FileUrl).HasMaxLength(1024);
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.MediaType).HasMaxLength(255);
            entity.Property(e => e.Context).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.ProviderPublicId).HasMaxLength(255);

            // Cấu hình mối quan hệ: Một User có thể sở hữu nhiều Media
            entity.HasOne(d => d.OwnerUser)
                .WithMany() // Giả sử User không cần list Media trực tiếp
                .HasForeignKey(d => d.OwnerUserId)
                .OnDelete(DeleteBehavior.ClientSetNull); // Hoặc .Restrict tùy logic của bạn

            entity.HasOne(d => d.Lesson).WithMany(p => p.Media)
                .HasForeignKey(d => d.LessonId)
                .IsRequired(false) // Quan trọng: Cho phép LessonId là null
                .HasConstraintName("FK__Media__LessonId__114A936A");

            // Cấu hình mối quan hệ tùy chọn với TutorProfile (cho chứng chỉ)
            entity.HasOne(d => d.TutorProfile)
                .WithMany(p => p.Certificates) // TutorProfile có ICollection<Media> Certificates
                .HasForeignKey(d => d.TutorProfileId)
                .IsRequired(false); // Quan trọng: Cho phép TutorProfileId là null
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Message__C87C0C9C8E34634D");

            entity.ToTable("Message");

            entity.Property(e => e.Content).HasColumnType("text");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(255);

            entity.HasOne(d => d.Receiver).WithMany(p => p.MessageReceivers)
                .HasForeignKey(d => d.ReceiverId)
                .HasConstraintName("FK__Message__Receive__19DFD96B");

            entity.HasOne(d => d.Sender).WithMany(p => p.MessageSenders)
                .HasForeignKey(d => d.SenderId)
                .HasConstraintName("FK__Message__SenderI__18EBB532");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Notifica__20CF2E120CBDEB29");

            entity.ToTable("Notification");

            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.Status).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Notificat__UserI__1AD3FDA4");
        });

        modelBuilder.Entity<ParentProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ParentPr__D339516FB6AE405F");

            entity.ToTable("ParentProfile");

            entity.Property(e => e.Relationship).HasMaxLength(255);

            entity.HasOne(d => d.LinkedStudent).WithMany(p => p.ParentProfiles)
                .HasForeignKey(d => d.LinkedStudentId)
                .HasConstraintName("FK__ParentPro__Linke__05D8E0BE");

            entity.HasOne(d => d.User).WithMany(p => p.ParentProfiles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__ParentPro__UserI__04E4BC85");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Report__D5BD48055AA94599");

            entity.ToTable("Report");

            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Status).HasMaxLength(255);

            entity.HasOne(d => d.Reporter).WithMany(p => p.ReportReporters)
                .HasForeignKey(d => d.ReporterId)
                .HasConstraintName("FK__Report__Reporter__160F4887");

            entity.HasOne(d => d.TargetLesson).WithMany(p => p.Reports)
                .HasForeignKey(d => d.TargetLessonId)
                .HasConstraintName("FK__Report__TargetLe__17F790F9");

            entity.HasOne(d => d.TargetUser).WithMany(p => p.ReportTargetUsers)
                .HasForeignKey(d => d.TargetUserId)
                .HasConstraintName("FK__Report__TargetUs__17036CC0");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Role__8AFACE1A59C340B0");

            entity.ToTable("Role");

            entity.Property(e => e.RoleName).HasConversion<string>().HasMaxLength(255);
        });

        modelBuilder.Entity<StudentProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StudentP__32C52B9926DD24AA");

            entity.ToTable("StudentProfile");

            entity.Property(e => e.PreferredSubjects).HasMaxLength(255);

            entity.HasOne(d => d.EducationLevel).WithMany(p => p.StudentProfiles)
                .HasForeignKey(d => d.EducationLevelId)
                .HasConstraintName("FK__StudentPr__Educa__03F0984C");

            entity.HasOne(d => d.User).WithMany(p => p.StudentProfiles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__StudentPr__UserI__02FC7413");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Subject__AC1BA3A8ED7AD384");

            entity.ToTable("Subject");

            entity.Property(e => e.SubjectName).HasMaxLength(255);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Transact__55433A6BD42E289E");

            entity.ToTable("Transaction");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Status).HasMaxLength(255);
            entity.Property(e => e.Type).HasMaxLength(255);

            entity.HasOne(d => d.Wallet).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.WalletId)
                .HasConstraintName("FK__Transacti__Walle__1CBC4616");
        });

        modelBuilder.Entity<TutorProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TutorPro__77C70FE2F53C4D03");

            entity.ToTable("TutorProfile");

            entity.Property(e => e.Bio).HasColumnType("text");
            entity.Property(e => e.ExperienceDetails).HasColumnType("text");

            entity.HasOne(d => d.User).WithMany(p => p.TutorProfiles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__TutorProf__UserI__06CD04F7");

        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User__1788CC4C79B935BF");

            entity.ToTable("User");

            entity.HasIndex(e => e.Email, "UQ__User__A9D105343AB23C97").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(255);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(255);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(255);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__User__RoleId__02084FDA");
        });

        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Wallet__84D4F90EC6481D7E");

            entity.ToTable("Wallet");

            entity.Property(e => e.Balance).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.User).WithMany(p => p.Wallets)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Wallet__UserId__1BC821DD");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
