using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DttsDataLayer.MaruOraModel;

public partial class DbContextMaruapula : DbContext
{
    public DbContextMaruapula()
    {
    }

    public DbContextMaruapula(DbContextOptions<DbContextMaruapula> options)
        : base(options)
    {
    }

    public virtual DbSet<Answer> Answers { get; set; }

    public virtual DbSet<Candidate> Candidates { get; set; }

    public virtual DbSet<Dlclass> Dlclasses { get; set; }

    public virtual DbSet<DttsTestresult> DttsTestresults { get; set; }

    public virtual DbSet<Duplicateresult> Duplicateresults { get; set; }

    public virtual DbSet<Duplicateresultview> Duplicateresultviews { get; set; }

    public virtual DbSet<Frequency> Frequencies { get; set; }

    public virtual DbSet<Hqlogonslip> Hqlogonslips { get; set; }

    public virtual DbSet<Hqqpanswer> Hqqpanswers { get; set; }

    public virtual DbSet<Hqqpprint> Hqqpprints { get; set; }

    public virtual DbSet<Hqqpquestion> Hqqpquestions { get; set; }

    public virtual DbSet<Hqqprintdtl> Hqqprintdtls { get; set; }

    public virtual DbSet<Hqquestionpaper> Hqquestionpapers { get; set; }

    public virtual DbSet<Hqtestbooking> Hqtestbookings { get; set; }

    public virtual DbSet<Hqtreprintdtl> Hqtreprintdtls { get; set; }

    public virtual DbSet<Hqtrestartdtl> Hqtrestartdtls { get; set; }

    public virtual DbSet<Jobsscheduled> Jobsscheduleds { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<Logdtl> Logdtls { get; set; }

    public virtual DbSet<Menuitem> Menuitems { get; set; }

    public virtual DbSet<Menuitemsoperation> Menuitemsoperations { get; set; }

    public virtual DbSet<Mnurecentvisit> Mnurecentvisits { get; set; }

    public virtual DbSet<Nationality> Nationalities { get; set; }

    public virtual DbSet<Operation> Operations { get; set; }

    public virtual DbSet<Qsnreview> Qsnreviews { get; set; }

    public virtual DbSet<Qsnreviewdtl> Qsnreviewdtls { get; set; }

    public virtual DbSet<Qsnsimage> Qsnsimages { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<Questiondlclass> Questiondlclasses { get; set; }

    public virtual DbSet<Questionpapergeneration> Questionpapergenerations { get; set; }

    public virtual DbSet<Questionselected> Questionselecteds { get; set; }

    public virtual DbSet<Questionswap> Questionswaps { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Stdvalue> Stdvalues { get; set; }

    public virtual DbSet<Stdvaluegroup> Stdvaluegroups { get; set; }

    public virtual DbSet<Subtopic> Subtopics { get; set; }

    public virtual DbSet<Systemaccessright> Systemaccessrights { get; set; }

    public virtual DbSet<Systemaccessrightsoperation> Systemaccessrightsoperations { get; set; }

    public virtual DbSet<Systemparameter> Systemparameters { get; set; }

    public virtual DbSet<Testcanceldtl> Testcanceldtls { get; set; }

    public virtual DbSet<Testlocation> Testlocations { get; set; }

    public virtual DbSet<Testtemplate> Testtemplates { get; set; }

    public virtual DbSet<Theorytestcancelledview> Theorytestcancelledviews { get; set; }

    public virtual DbSet<Theorytestresultsview> Theorytestresultsviews { get; set; }

    public virtual DbSet<Ttlesson> Ttlessons { get; set; }

    public virtual DbSet<Uploadtestresult> Uploadtestresults { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Userrole> Userroles { get; set; }

    public virtual DbSet<Vprintquestionpaper> Vprintquestionpapers { get; set; }

    public virtual DbSet<Weeklytestresult> Weeklytestresults { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseOracle("User Id=maruapuladev;Password=password;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=IRT01SW0012.gob.gov.bw)(PORT=1521))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=dttsdev.gob.gov.bw)))");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("MARUAPULADEV")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasKey(e => e.Anssysid).HasName("PK_ANSWER_ANSSYSID");

            entity.ToTable("ANSWER");

            entity.Property(e => e.Anssysid)
                .HasPrecision(18)
                .ValueGeneratedNever()
                .HasColumnName("ANSSYSID");
            entity.Property(e => e.Ansengdesc)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("ANSENGDESC");
            entity.Property(e => e.Ansiscorrect)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ANSISCORRECT");
            entity.Property(e => e.Ansqsnsysid)
                .HasPrecision(10)
                .HasColumnName("ANSQSNSYSID");
            entity.Property(e => e.Anssetsdesc)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("ANSSETSDESC");
        });

        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.HasKey(e => e.Cndsysid).HasName("PK_CANDIDATES_CNDSYSID");

            entity.ToTable("CANDIDATES");

            entity.HasIndex(e => e.Cndid, "UK_CANDIDATES_CNDID").IsUnique();

            entity.Property(e => e.Cndsysid)
                .HasPrecision(18)
                .ValueGeneratedNever()
                .HasColumnName("CNDSYSID");
            entity.Property(e => e.Cndage)
                .HasPrecision(2)
                .HasColumnName("CNDAGE");
            entity.Property(e => e.Cndbirthdate)
                .HasColumnType("DATE")
                .HasColumnName("CNDBIRTHDATE");
            entity.Property(e => e.Cndcreatedby)
                .HasPrecision(10)
                .HasColumnName("CNDCREATEDBY");
            entity.Property(e => e.Cndcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("CNDCREATEDON");
            entity.Property(e => e.Cndfirstname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CNDFIRSTNAME");
            entity.Property(e => e.Cndgender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CNDGENDER");
            entity.Property(e => e.Cndid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CNDID");
            entity.Property(e => e.Cndidtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('O') ")
                .IsFixedLength()
                .HasColumnName("CNDIDTYPE");
            entity.Property(e => e.Cndisliterate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("('Y') ")
                .IsFixedLength()
                .HasColumnName("CNDISLITERATE");
            entity.Property(e => e.Cndmodifiedby)
                .HasPrecision(10)
                .HasColumnName("CNDMODIFIEDBY");
            entity.Property(e => e.Cndmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("CNDMODIFIEDON");
            entity.Property(e => e.Cndntysysid)
                .HasPrecision(10)
                .HasColumnName("CNDNTYSYSID");
            entity.Property(e => e.Cndphoto)
                .HasColumnType("BLOB")
                .HasColumnName("CNDPHOTO");
            entity.Property(e => e.Cndsurname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CNDSURNAME");
        });

        modelBuilder.Entity<Dlclass>(entity =>
        {
            entity.HasKey(e => e.Dlcsysid).HasName("PK_DLCLASSES_DLCSYSID");

            entity.ToTable("DLCLASSES");

            entity.HasIndex(e => e.Dlccode, "UK_DLCLASSES_DLCCODE").IsUnique();

            entity.HasIndex(e => e.Dlcdesc, "UK_DLCLASSES_DLCDESC").IsUnique();

            entity.Property(e => e.Dlcsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("DLCSYSID");
            entity.Property(e => e.Dlccode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DLCCODE");
            entity.Property(e => e.Dlccreatedby)
                .HasPrecision(10)
                .HasColumnName("DLCCREATEDBY");
            entity.Property(e => e.Dlccreatedon)
                .HasColumnType("DATE")
                .HasColumnName("DLCCREATEDON");
            entity.Property(e => e.Dlcdesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DLCDESC");
            entity.Property(e => e.Dlcmodifiedby)
                .HasPrecision(10)
                .HasColumnName("DLCMODIFIEDBY");
            entity.Property(e => e.Dlcmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("DLCMODIFIEDON");
        });

        modelBuilder.Entity<DttsTestresult>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DTTS_TESTRESULTS");

            entity.Property(e => e.Dtrcandidatesysid)
                .HasPrecision(18)
                .HasColumnName("DTRCANDIDATESYSID");
            entity.Property(e => e.Dtrclasssysid)
                .HasPrecision(18)
                .HasColumnName("DTRCLASSSYSID");
            entity.Property(e => e.Dtrcorrectanswers)
                .HasPrecision(5)
                .HasColumnName("DTRCORRECTANSWERS");
            entity.Property(e => e.Dtrerrordescription)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DTRERRORDESCRIPTION");
            entity.Property(e => e.DtrexamDate)
                .HasColumnType("DATE")
                .HasColumnName("DTREXAM_DATE");
            entity.Property(e => e.Dtrexaminerid)
                .HasPrecision(18)
                .HasColumnName("DTREXAMINERID");
            entity.Property(e => e.Dtrinsertedby)
                .HasPrecision(18)
                .HasColumnName("DTRINSERTEDBY");
            entity.Property(e => e.Dtrinsertedon)
                .HasColumnType("DATE")
                .HasColumnName("DTRINSERTEDON");
            entity.Property(e => e.Dtrlocation)
                .HasPrecision(18)
                .HasColumnName("DTRLOCATION");
            entity.Property(e => e.Dtrpassmark)
                .HasPrecision(5)
                .HasColumnName("DTRPASSMARK");
            entity.Property(e => e.Dtrprocessedby)
                .HasPrecision(18)
                .HasColumnName("DTRPROCESSEDBY");
            entity.Property(e => e.Dtrprocessedon)
                .HasColumnType("DATE")
                .HasColumnName("DTRPROCESSEDON");
            entity.Property(e => e.Dtrresult)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DTRRESULT");
            entity.Property(e => e.Dtrstatus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DTRSTATUS");
            entity.Property(e => e.Dtrsysid)
                .HasPrecision(18)
                .ValueGeneratedOnAdd()
                .HasColumnName("DTRSYSID");
            entity.Property(e => e.Dtrtheorytestresultrefno)
                .HasMaxLength(26)
                .IsUnicode(false)
                .HasColumnName("DTRTHEORYTESTRESULTREFNO");
            entity.Property(e => e.Dtrtimeslot)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DTRTIMESLOT");
            entity.Property(e => e.Dtrtotalquestions)
                .HasPrecision(5)
                .HasColumnName("DTRTOTALQUESTIONS");
        });

        modelBuilder.Entity<Duplicateresult>(entity =>
        {
            entity.HasKey(e => e.Dtrsysid).HasName("PK_DUPLICATERESULT_DTRSYSID");

            entity.ToTable("DUPLICATERESULT");

            entity.Property(e => e.Dtrsysid)
                .HasPrecision(10)
                .HasColumnName("DTRSYSID");
            entity.Property(e => e.Dtrhqpsysid)
                .HasPrecision(18)
                .HasColumnName("DTRHQPSYSID");
            entity.Property(e => e.Dtrissuedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("DTRISSUEDBYUSRSYSID");
            entity.Property(e => e.Dtrissuedon)
                .HasColumnType("DATE")
                .HasColumnName("DTRISSUEDON");
            entity.Property(e => e.Dtrreceiptdate)
                .HasColumnType("DATE")
                .HasColumnName("DTRRECEIPTDATE");
            entity.Property(e => e.Dtrreceiptno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DTRRECEIPTNO");

            entity.HasOne(d => d.Dtrhqpsys).WithMany(p => p.Duplicateresults)
                .HasForeignKey(d => d.Dtrhqpsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DUPLICATERESULT_HQQUESTIONP");

            entity.HasOne(d => d.Dtrissuedbyusrsys).WithMany(p => p.Duplicateresults)
                .HasForeignKey(d => d.Dtrissuedbyusrsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DUPLICATERESULT_USERS");
        });

        modelBuilder.Entity<Duplicateresultview>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DUPLICATERESULTVIEW");

            entity.Property(e => e.Cndage)
                .HasPrecision(2)
                .HasColumnName("CNDAGE");
            entity.Property(e => e.Cndbirthdate)
                .HasColumnType("DATE")
                .HasColumnName("CNDBIRTHDATE");
            entity.Property(e => e.Cndid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CNDID");
            entity.Property(e => e.Cndname)
                .HasMaxLength(61)
                .IsUnicode(false)
                .HasColumnName("CNDNAME");
            entity.Property(e => e.Cndsysid)
                .HasPrecision(18)
                .HasColumnName("CNDSYSID");
            entity.Property(e => e.Dlccode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DLCCODE");
            entity.Property(e => e.Dlcdesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DLCDESC");
            entity.Property(e => e.Dtrreceiptdate)
                .HasColumnType("DATE")
                .HasColumnName("DTRRECEIPTDATE");
            entity.Property(e => e.Dtrreceiptno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DTRRECEIPTNO");
            entity.Property(e => e.Examinername)
                .HasMaxLength(61)
                .IsUnicode(false)
                .HasColumnName("EXAMINERNAME");
            entity.Property(e => e.Gender)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("GENDER");
            entity.Property(e => e.Hqpcorrectans)
                .HasPrecision(2)
                .HasColumnName("HQPCORRECTANS");
            entity.Property(e => e.Hqpduplicateissued)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPDUPLICATEISSUED");
            entity.Property(e => e.Hqphtbsysid)
                .HasPrecision(10)
                .HasColumnName("HQPHTBSYSID");
            entity.Property(e => e.Hqpresult)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPRESULT");
            entity.Property(e => e.Hqpresultserialno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HQPRESULTSERIALNO");
            entity.Property(e => e.Hqpstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("HQPSTSSVCODE");
            entity.Property(e => e.Hqpsysid)
                .HasPrecision(18)
                .HasColumnName("HQPSYSID");
            entity.Property(e => e.Hqptotquestions)
                .HasPrecision(2)
                .HasColumnName("HQPTOTQUESTIONS");
            entity.Property(e => e.Hqpwrongans)
                .HasPrecision(2)
                .HasColumnName("HQPWRONGANS");
            entity.Property(e => e.Htbcndsysid)
                .HasPrecision(18)
                .HasColumnName("HTBCNDSYSID");
            entity.Property(e => e.Htbdate)
                .HasColumnType("DATE")
                .HasColumnName("HTBDATE");
            entity.Property(e => e.Htbdlcsysid)
                .HasPrecision(10)
                .HasColumnName("HTBDLCSYSID");
            entity.Property(e => e.Htbtimeslot)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("HTBTIMESLOT");
            entity.Property(e => e.Htbtlsysid)
                .HasPrecision(10)
                .HasColumnName("HTBTLSYSID");
            entity.Property(e => e.Ntydesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NTYDESC");
            entity.Property(e => e.Tlcode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("TLCODE");
            entity.Property(e => e.Tlname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TLNAME");
            entity.Property(e => e.Tlsysid)
                .HasPrecision(10)
                .HasColumnName("TLSYSID");
            entity.Property(e => e.Ttpassmark)
                .HasPrecision(2)
                .HasColumnName("TTPASSMARK");
            entity.Property(e => e.Usrpoid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("USRPOID");
        });

        modelBuilder.Entity<Frequency>(entity =>
        {
            entity.HasKey(e => e.Frqid).HasName("PK_FREQUENCY_FRQID");

            entity.ToTable("FREQUENCY");

            entity.HasIndex(e => e.Frqdesc, "UK_FREQUENCY_FRQDESC").IsUnique();

            entity.Property(e => e.Frqid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FRQID");
            entity.Property(e => e.Frqdesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FRQDESC");
        });

        modelBuilder.Entity<Hqlogonslip>(entity =>
        {
            entity.HasKey(e => e.Hqlsysid).HasName("PK_HQLOGONSLIPS_HQLSYSID");

            entity.ToTable("HQLOGONSLIPS");

            entity.Property(e => e.Hqlsysid)
                .HasPrecision(18)
                .HasColumnName("HQLSYSID");
            entity.Property(e => e.Hqgeneratedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("HQGENERATEDBYUSRSYSID");
            entity.Property(e => e.Hqgeneratedon)
                .HasColumnType("DATE")
                .HasColumnName("HQGENERATEDON");
            entity.Property(e => e.Hqlhqpsysid)
                .HasPrecision(18)
                .HasColumnName("HQLHQPSYSID");
            entity.Property(e => e.Hqlpassword)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("HQLPASSWORD");

            entity.HasOne(d => d.Hqgeneratedbyusrsys).WithMany(p => p.Hqlogonslips)
                .HasForeignKey(d => d.Hqgeneratedbyusrsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HQLOGONSLIPS_USERS");

            entity.HasOne(d => d.Hqlhqpsys).WithMany(p => p.Hqlogonslips)
                .HasForeignKey(d => d.Hqlhqpsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HQLOGONSLIPS_HQQUESTIONPAPE");
        });

        modelBuilder.Entity<Hqqpanswer>(entity =>
        {
            entity.HasKey(e => e.Hqpasysid).HasName("PK_HQQPANSWERS_HQPASYSID");

            entity.ToTable("HQQPANSWERS");

            entity.Property(e => e.Hqpasysid)
                .HasPrecision(18)
                .ValueGeneratedNever()
                .HasColumnName("HQPASYSID");
            entity.Property(e => e.Hqpaanssysid)
                .HasPrecision(18)
                .HasColumnName("HQPAANSSYSID");
            entity.Property(e => e.Hqpaengdesc)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HQPAENGDESC");
            entity.Property(e => e.Hqpahqpqsysid)
                .HasPrecision(18)
                .HasColumnName("HQPAHQPQSYSID");
            entity.Property(e => e.Hqpaiscorrect)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPAISCORRECT");
            entity.Property(e => e.Hqpaisselected)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPAISSELECTED");
            entity.Property(e => e.Hqparandom)
                .HasColumnType("NUMBER")
                .HasColumnName("HQPARANDOM");
            entity.Property(e => e.Hqpasetsdesc)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HQPASETSDESC");

            entity.HasOne(d => d.Hqpahqpqsys).WithMany(p => p.Hqqpanswers)
                .HasForeignKey(d => d.Hqpahqpqsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HQQPANSWERS_HQQPQUESTIONS");
        });

        modelBuilder.Entity<Hqqpprint>(entity =>
        {
            entity.HasKey(e => e.Hqppsysid).HasName("PK_HQQPPRINT_HQPPSYSID");

            entity.ToTable("HQQPPRINT");

            entity.Property(e => e.Hqppsysid)
                .HasPrecision(10)
                .HasColumnName("HQPPSYSID");
            entity.Property(e => e.Hqpphqpsysid)
                .HasPrecision(18)
                .HasColumnName("HQPPHQPSYSID");
            entity.Property(e => e.Hqpprintedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("HQPPRINTEDBYUSRSYSID");
            entity.Property(e => e.Hqpprintedon)
                .HasColumnType("DATE")
                .HasColumnName("HQPPRINTEDON");

            entity.HasOne(d => d.Hqpphqpsys).WithMany(p => p.Hqqpprints)
                .HasForeignKey(d => d.Hqpphqpsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HQQPPRINTDTLS_HQQUESTIONPAP");

            entity.HasOne(d => d.Hqpprintedbyusrsys).WithMany(p => p.Hqqpprints)
                .HasForeignKey(d => d.Hqpprintedbyusrsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HQQPPRINTDTLS_USERS");
        });

        modelBuilder.Entity<Hqqpquestion>(entity =>
        {
            entity.HasKey(e => e.Hqpqsysid).HasName("PK_HQQPQUESTIONS_HQPQSYSID");

            entity.ToTable("HQQPQUESTIONS");

            entity.Property(e => e.Hqpqsysid)
                .HasPrecision(18)
                .ValueGeneratedNever()
                .HasColumnName("HQPQSYSID");
            entity.Property(e => e.Hqpqengdesc)
                .HasMaxLength(260)
                .IsUnicode(false)
                .HasColumnName("HQPQENGDESC");
            entity.Property(e => e.Hqpqhqpsysid)
                .HasPrecision(18)
                .HasColumnName("HQPQHQPSYSID");
            entity.Property(e => e.Hqpqimage)
                .HasColumnType("BLOB")
                .HasColumnName("HQPQIMAGE");
            entity.Property(e => e.Hqpqqsnno)
                .HasPrecision(18)
                .HasColumnName("HQPQQSNNO");
            entity.Property(e => e.Hqpqqsnsysid)
                .HasPrecision(18)
                .HasColumnName("HQPQQSNSYSID");
            entity.Property(e => e.Hqpqrandom)
                .HasColumnType("NUMBER")
                .HasColumnName("HQPQRANDOM");
            entity.Property(e => e.Hqpqreviewflag)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPQREVIEWFLAG");
            entity.Property(e => e.Hqpqsetdesc)
                .HasMaxLength(260)
                .IsUnicode(false)
                .HasColumnName("HQPQSETDESC");
            entity.Property(e => e.Hqpqtimeanswrd)
                .HasColumnType("DATE")
                .HasColumnName("HQPQTIMEANSWRD");
        });

        modelBuilder.Entity<Hqqprintdtl>(entity =>
        {
            entity.HasKey(e => e.Hqqpdsysid).HasName("PK_HQQPRINTDTLS_HQQPDSYSID");

            entity.ToTable("HQQPRINTDTLS");

            entity.Property(e => e.Hqqpdsysid)
                .HasPrecision(10)
                .HasColumnName("HQQPDSYSID");
            entity.Property(e => e.Hqqpddlcsysid)
                .HasPrecision(10)
                .HasColumnName("HQQPDDLCSYSID");
            entity.Property(e => e.Hqqpdhqppsysid)
                .HasPrecision(10)
                .HasColumnName("HQQPDHQPPSYSID");
        });

        modelBuilder.Entity<Hqquestionpaper>(entity =>
        {
            entity.HasKey(e => e.Hqpsysid).HasName("PK_HQQUESTIONPAPERS_HQPSYSID");

            entity.ToTable("HQQUESTIONPAPERS");

            entity.Property(e => e.Hqpsysid)
                .HasPrecision(18)
                .ValueGeneratedNever()
                .HasColumnName("HQPSYSID");
            entity.Property(e => e.Hqpabadonreason)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HQPABADONREASON");
            entity.Property(e => e.Hqpcndloggedin)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPCNDLOGGEDIN");
            entity.Property(e => e.Hqpcndpresent)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPCNDPRESENT");
            entity.Property(e => e.Hqpcorrectans)
                .HasPrecision(2)
                .HasColumnName("HQPCORRECTANS");
            entity.Property(e => e.Hqpduplicateissued)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPDUPLICATEISSUED");
            entity.Property(e => e.Hqpexamendtime)
                .HasColumnType("DATE")
                .HasColumnName("HQPEXAMENDTIME");
            entity.Property(e => e.Hqpexaminerusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("HQPEXAMINERUSRSYSID");
            entity.Property(e => e.Hqpexamstarttime)
                .HasColumnType("DATE")
                .HasColumnName("HQPEXAMSTARTTIME");
            entity.Property(e => e.Hqphtbsysid)
                .HasPrecision(10)
                .HasColumnName("HQPHTBSYSID");
            entity.Property(e => e.Hqprefnum)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("HQPREFNUM");
            entity.Property(e => e.Hqpresult)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPRESULT");
            entity.Property(e => e.Hqpresultprinted)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPRESULTPRINTED");
            entity.Property(e => e.Hqpresultserialno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HQPRESULTSERIALNO");
            entity.Property(e => e.Hqpslctlanguage)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPSLCTLANGUAGE");
            entity.Property(e => e.Hqpstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("HQPSTSSVCODE");
            entity.Property(e => e.Hqptestduration)
                .HasPrecision(2)
                .HasColumnName("HQPTESTDURATION");
            entity.Property(e => e.Hqptimeleft)
                .HasPrecision(2)
                .HasDefaultValueSql("0")
                .HasColumnName("HQPTIMELEFT");
            entity.Property(e => e.Hqptotquestions)
                .HasPrecision(2)
                .HasColumnName("HQPTOTQUESTIONS");
            entity.Property(e => e.Hqpwrongans)
                .HasPrecision(2)
                .HasColumnName("HQPWRONGANS");

            entity.HasOne(d => d.Hqpexaminerusrsys).WithMany(p => p.Hqquestionpapers)
                .HasForeignKey(d => d.Hqpexaminerusrsysid)
                .HasConstraintName("FK_HQQUESTIONPAPERS_USERS");

            entity.HasOne(d => d.Hqphtbsys).WithMany(p => p.Hqquestionpapers)
                .HasForeignKey(d => d.Hqphtbsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HQQUESTIONPAPERS_HQTE_ADV6");
        });

        modelBuilder.Entity<Hqtestbooking>(entity =>
        {
            entity.HasKey(e => e.Htbsysid).HasName("PK_HQTESTBOOKINGS_HTBSYSID");

            entity.ToTable("HQTESTBOOKINGS");

            entity.Property(e => e.Htbsysid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("HTBSYSID");
            entity.Property(e => e.Htbcndsysid)
                .HasPrecision(18)
                .HasColumnName("HTBCNDSYSID");
            entity.Property(e => e.Htbcreatedby)
                .HasPrecision(10)
                .HasColumnName("HTBCREATEDBY");
            entity.Property(e => e.Htbcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("HTBCREATEDON");
            entity.Property(e => e.Htbdate)
                .HasColumnType("DATE")
                .HasColumnName("HTBDATE");
            entity.Property(e => e.Htbdlcsysid)
                .HasPrecision(10)
                .HasColumnName("HTBDLCSYSID");
            entity.Property(e => e.Htbmodifiedby)
                .HasPrecision(10)
                .HasColumnName("HTBMODIFIEDBY");
            entity.Property(e => e.Htbmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("HTBMODIFIEDON");
            entity.Property(e => e.Htbstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("HTBSTSSVCODE");
            entity.Property(e => e.Htbtimeslot)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("HTBTIMESLOT");
            entity.Property(e => e.Htbtlsysid)
                .HasPrecision(10)
                .HasColumnName("HTBTLSYSID");
            entity.Property(e => e.Language)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("LANGUAGE");
        });

        modelBuilder.Entity<Hqtreprintdtl>(entity =>
        {
            entity.HasKey(e => e.Hqtrsysid).HasName("PK_HQTREPRINTDTLS_HQTRSYSID");

            entity.ToTable("HQTREPRINTDTLS");

            entity.Property(e => e.Hqtrsysid)
                .HasPrecision(10)
                .HasColumnName("HQTRSYSID");
            entity.Property(e => e.Hqtreprintbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("HQTREPRINTBYUSRSYSID");
            entity.Property(e => e.Hqtrhqpsysid)
                .HasPrecision(18)
                .HasColumnName("HQTRHQPSYSID");
            entity.Property(e => e.Hqtrreasons)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HQTRREASONS");
            entity.Property(e => e.Hqtrreprinton)
                .HasColumnType("DATE")
                .HasColumnName("HQTRREPRINTON");

            entity.HasOne(d => d.Hqtreprintbyusrsys).WithMany(p => p.Hqtreprintdtls)
                .HasForeignKey(d => d.Hqtreprintbyusrsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HQTTRREPRINTDTLS_USERS");

            entity.HasOne(d => d.Hqtrhqpsys).WithMany(p => p.Hqtreprintdtls)
                .HasForeignKey(d => d.Hqtrhqpsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HQTTRREPRINTDTLS_HQQUESTION");
        });

        modelBuilder.Entity<Hqtrestartdtl>(entity =>
        {
            entity.HasKey(e => e.Hqtrsysid).HasName("PK_HQTRESTARTDTLS_HQTRSYSID");

            entity.ToTable("HQTRESTARTDTLS");

            entity.Property(e => e.Hqtrsysid)
                .HasPrecision(10)
                .HasColumnName("HQTRSYSID");
            entity.Property(e => e.Hqtrestartbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("HQTRESTARTBYUSRSYSID");
            entity.Property(e => e.Hqtrestarton)
                .HasColumnType("DATE")
                .HasColumnName("HQTRESTARTON");
            entity.Property(e => e.Hqtrhqpsysid)
                .HasPrecision(18)
                .HasColumnName("HQTRHQPSYSID");
            entity.Property(e => e.Hqtrreasons)
                .IsUnicode(false)
                .HasColumnName("HQTRREASONS");

            entity.HasOne(d => d.Hqtrestartbyusrsys).WithMany(p => p.Hqtrestartdtls)
                .HasForeignKey(d => d.Hqtrestartbyusrsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HQTRESTARTDTLS_USERS");

            entity.HasOne(d => d.Hqtrhqpsys).WithMany(p => p.Hqtrestartdtls)
                .HasForeignKey(d => d.Hqtrhqpsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HQTRESTARTDTLS_HQQUESTIONPA");
        });

        modelBuilder.Entity<Jobsscheduled>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("JOBSSCHEDULED");

            entity.Property(e => e.Jscreatedbyusrsysid)
                .HasPrecision(18)
                .HasColumnName("JSCREATEDBYUSRSYSID");
            entity.Property(e => e.Jscreatedon)
                .HasColumnType("DATE")
                .HasColumnName("JSCREATEDON");
            entity.Property(e => e.Jsdate)
                .HasColumnType("DATE")
                .HasColumnName("JSDATE");
            entity.Property(e => e.Jsid)
                .HasPrecision(18)
                .HasColumnName("JSID");
            entity.Property(e => e.Jsoraid)
                .HasPrecision(18)
                .HasColumnName("JSORAID");
            entity.Property(e => e.Jsstssvcode)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("JSSTSSVCODE");
            entity.Property(e => e.Jssysid)
                .HasPrecision(18)
                .HasColumnName("JSSYSID");
            entity.Property(e => e.Jstlsysid)
                .HasPrecision(18)
                .HasColumnName("JSTLSYSID");
            entity.Property(e => e.Jsusrsysid)
                .HasPrecision(18)
                .HasColumnName("JSUSRSYSID");
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.Lsnsysid).HasName("PK_LESSONS_LSNSYSID");

            entity.ToTable("LESSONS");

            entity.HasIndex(e => e.Lsndesc, "UK_LESSONS_LSNDESC").IsUnique();

            entity.HasIndex(e => e.Lsnid, "UK_LESSONS_LSNID").IsUnique();

            entity.Property(e => e.Lsnsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("LSNSYSID");
            entity.Property(e => e.Lsncreatedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("LSNCREATEDBYUSRSYSID");
            entity.Property(e => e.Lsncreatedon)
                .HasColumnType("DATE")
                .HasColumnName("LSNCREATEDON");
            entity.Property(e => e.Lsndesc)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("LSNDESC");
            entity.Property(e => e.Lsnid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("LSNID");
            entity.Property(e => e.Lsnmodifiedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("LSNMODIFIEDBYUSRSYSID");
            entity.Property(e => e.Lsnmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("LSNMODIFIEDON");
            entity.Property(e => e.Lsnobsorsn)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("LSNOBSORSN");
            entity.Property(e => e.Lsnstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("LSNSTSSVCODE");

            entity.HasOne(d => d.Lsncreatedbyusrsys).WithMany(p => p.LessonLsncreatedbyusrsys)
                .HasForeignKey(d => d.Lsncreatedbyusrsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LESSONS_USERS");

            entity.HasOne(d => d.Lsnmodifiedbyusrsys).WithMany(p => p.LessonLsnmodifiedbyusrsys)
                .HasForeignKey(d => d.Lsnmodifiedbyusrsysid)
                .HasConstraintName("FK_LESSONS_USERS1");
        });

        modelBuilder.Entity<Logdtl>(entity =>
        {
            entity.HasKey(e => e.Lognum).HasName("PK_LOGDTLS_LOGNUM");

            entity.ToTable("LOGDTLS");

            entity.Property(e => e.Lognum)
                .HasPrecision(10)
                .HasColumnName("LOGNUM");
            entity.Property(e => e.Logdate)
                .HasColumnType("DATE")
                .HasColumnName("LOGDATE");
            entity.Property(e => e.Logdesc)
                .IsUnicode(false)
                .HasColumnName("LOGDESC");
            entity.Property(e => e.Logusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("LOGUSRSYSID");

            entity.HasOne(d => d.Logusrsys).WithMany(p => p.Logdtls)
                .HasForeignKey(d => d.Logusrsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LOGDTLS_USERS");
        });

        modelBuilder.Entity<Menuitem>(entity =>
        {
            entity.HasKey(e => e.Mnuid).HasName("PK_MENUITEMS_MNUID");

            entity.ToTable("MENUITEMS");

            entity.Property(e => e.Mnuid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("MNUID");
            entity.Property(e => e.Mnucreatedby)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MNUCREATEDBY");
            entity.Property(e => e.Mnucreatedon)
                .HasColumnType("DATE")
                .HasColumnName("MNUCREATEDON");
            entity.Property(e => e.Mnudisplayorder)
                .HasPrecision(2)
                .HasColumnName("MNUDISPLAYORDER");
            entity.Property(e => e.Mnuenabled)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MNUENABLED");
            entity.Property(e => e.Mnuhelppage)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MNUHELPPAGE");
            entity.Property(e => e.Mnumodifiedby)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MNUMODIFIEDBY");
            entity.Property(e => e.Mnumodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("MNUMODIFIEDON");
            entity.Property(e => e.Mnuname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("MNUNAME");
            entity.Property(e => e.Mnuparentmnuid)
                .HasPrecision(10)
                .HasColumnName("MNUPARENTMNUID");
            entity.Property(e => e.Mnuurl)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MNUURL");
        });

        modelBuilder.Entity<Menuitemsoperation>(entity =>
        {
            entity.HasKey(e => e.Mosysid).HasName("PK_MENUITEMSOPERATIONS_MOSYSID");

            entity.ToTable("MENUITEMSOPERATIONS");

            entity.Property(e => e.Mosysid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("MOSYSID");
            entity.Property(e => e.Momnuid)
                .HasPrecision(10)
                .HasColumnName("MOMNUID");
            entity.Property(e => e.Mooprsysid)
                .HasPrecision(10)
                .HasColumnName("MOOPRSYSID");
        });

        modelBuilder.Entity<Mnurecentvisit>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MNURECENTVISIT");

            entity.Property(e => e.Mrvmnuid)
                .HasPrecision(10)
                .HasColumnName("MRVMNUID");
            entity.Property(e => e.Mrvsno)
                .HasPrecision(10)
                .HasColumnName("MRVSNO");
            entity.Property(e => e.Mrvusrsysid)
                .HasPrecision(10)
                .HasColumnName("MRVUSRSYSID");
        });

        modelBuilder.Entity<Nationality>(entity =>
        {
            entity.HasKey(e => e.Ntysysid).HasName("PK_NATIONALITIES_NTYSYSID");

            entity.ToTable("NATIONALITIES");

            entity.HasIndex(e => e.Ntycode, "UK_NATIONALITIES_NTYCODE").IsUnique();

            entity.HasIndex(e => e.Ntydesc, "UK_NATIONALITIES_NTYDESC").IsUnique();

            entity.Property(e => e.Ntysysid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("NTYSYSID");
            entity.Property(e => e.Ntycode)
                .HasMaxLength(3)
                .IsFixedLength()
                .HasColumnName("NTYCODE");
            entity.Property(e => e.Ntycreatedby)
                .HasPrecision(10)
                .HasColumnName("NTYCREATEDBY");
            entity.Property(e => e.Ntycreatedon)
                .HasColumnType("DATE")
                .HasColumnName("NTYCREATEDON");
            entity.Property(e => e.Ntydesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NTYDESC");
            entity.Property(e => e.Ntymodifiedby)
                .HasPrecision(10)
                .HasColumnName("NTYMODIFIEDBY");
            entity.Property(e => e.Ntymodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("NTYMODIFIEDON");
        });

        modelBuilder.Entity<Operation>(entity =>
        {
            entity.HasKey(e => e.Oprsysid).HasName("PK_OPERATIONS_OPRSYSID");

            entity.ToTable("OPERATIONS");

            entity.Property(e => e.Oprsysid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("OPRSYSID");
            entity.Property(e => e.Oprcreatedby)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OPRCREATEDBY");
            entity.Property(e => e.Oprcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("OPRCREATEDON");
            entity.Property(e => e.Oprmodifiedby)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("OPRMODIFIEDBY");
            entity.Property(e => e.Oprmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("OPRMODIFIEDON");
            entity.Property(e => e.Oprname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OPRNAME");
        });

        modelBuilder.Entity<Qsnreview>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("QSNREVIEWS");

            entity.Property(e => e.Qrhqpsysid)
                .HasPrecision(18)
                .HasColumnName("QRHQPSYSID");
            entity.Property(e => e.Qrrevcnt)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("QRREVCNT");
            entity.Property(e => e.Qrreviewedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("QRREVIEWEDBYUSRSYSID");
            entity.Property(e => e.Qrreviewedon)
                .HasColumnType("DATE")
                .HasColumnName("QRREVIEWEDON");
            entity.Property(e => e.Qrreviewreasons)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("QRREVIEWREASONS");
            entity.Property(e => e.Qrreviewreqdbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("QRREVIEWREQDBYUSRSYSID");
            entity.Property(e => e.Qrreviewreqdon)
                .HasColumnType("DATE")
                .HasColumnName("QRREVIEWREQDON");
            entity.Property(e => e.Qrreviewstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("QRREVIEWSTSSVCODE");

            entity.HasOne(d => d.Qrhqpsys).WithMany()
                .HasForeignKey(d => d.Qrhqpsysid)
                .HasConstraintName("FK_QSNREVIEWS_QRHQPSYSID");

            entity.HasOne(d => d.Qrreviewedbyusrsys).WithMany()
                .HasForeignKey(d => d.Qrreviewedbyusrsysid)
                .HasConstraintName("FK_QSNREVIEWS_USERS");

            entity.HasOne(d => d.Qrreviewreqdbyusrsys).WithMany()
                .HasForeignKey(d => d.Qrreviewreqdbyusrsysid)
                .HasConstraintName("FK_QSNREVIEWS_USERS1");
        });

        modelBuilder.Entity<Qsnreviewdtl>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("QSNREVIEWDTLS");

            entity.Property(e => e.Qrshqpsysid)
                .HasColumnType("NUMBER")
                .HasColumnName("QRSHQPSYSID");
            entity.Property(e => e.Qrsqsnsysid)
                .HasPrecision(18)
                .HasColumnName("QRSQSNSYSID");
            entity.Property(e => e.Qrsrevcnt)
                .HasColumnType("NUMBER")
                .HasColumnName("QRSREVCNT");
        });

        modelBuilder.Entity<Qsnsimage>(entity =>
        {
            entity.HasKey(e => e.Qsnsysid).HasName("QUESTIONIMAGES_PK");

            entity.ToTable("QSNSIMAGES");

            entity.Property(e => e.Qsnsysid)
                .HasColumnType("NUMBER")
                .HasColumnName("QSNSYSID");
            entity.Property(e => e.Qsnimage)
                .HasColumnType("BLOB")
                .HasColumnName("QSNIMAGE");
            entity.Property(e => e.Qsnmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("QSNMODIFIEDON");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Qsnsysid).HasName("PK_QUESTIONS_QSNSYSID");

            entity.ToTable("QUESTIONS");

            entity.HasIndex(e => e.Qsnfrqid, "IND_QUESTIONS_QSNFRQID");

            entity.HasIndex(e => e.Qsnstpsysid, "IND_QUESTIONS_QSNSTPSYSID");

            entity.Property(e => e.Qsnsysid)
                .HasColumnType("NUMBER")
                .HasColumnName("QSNSYSID");
            entity.Property(e => e.Qsnapprovedbyusrsysid)
                .HasColumnType("NUMBER")
                .HasColumnName("QSNAPPROVEDBYUSRSYSID");
            entity.Property(e => e.Qsnapprovedon)
                .HasColumnType("DATE")
                .HasColumnName("QSNAPPROVEDON");
            entity.Property(e => e.Qsncreatedbyusrsysid)
                .HasColumnType("NUMBER")
                .HasColumnName("QSNCREATEDBYUSRSYSID");
            entity.Property(e => e.Qsncreatedon)
                .HasColumnType("DATE")
                .HasColumnName("QSNCREATEDON");
            entity.Property(e => e.Qsnengdesc)
                .HasMaxLength(260)
                .IsUnicode(false)
                .HasColumnName("QSNENGDESC");
            entity.Property(e => e.Qsnfrqid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("QSNFRQID");
            entity.Property(e => e.Qsnimage)
                .HasColumnType("BLOB")
                .HasColumnName("QSNIMAGE");
            entity.Property(e => e.Qsnlastseldate)
                .HasDefaultValueSql("sysdate")
                .HasColumnType("DATE")
                .HasColumnName("QSNLASTSELDATE");
            entity.Property(e => e.Qsnmodifiedbyusrsysid)
                .HasColumnType("NUMBER")
                .HasColumnName("QSNMODIFIEDBYUSRSYSID");
            entity.Property(e => e.Qsnmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("QSNMODIFIEDON");
            entity.Property(e => e.Qsnnooftimes)
                .HasPrecision(18)
                .HasDefaultValueSql("0")
                .HasColumnName("QSNNOOFTIMES");
            entity.Property(e => e.Qsnobsoletebyusrsysid)
                .HasColumnType("NUMBER")
                .HasColumnName("QSNOBSOLETEBYUSRSYSID");
            entity.Property(e => e.Qsnobsoleteon)
                .HasColumnType("DATE")
                .HasColumnName("QSNOBSOLETEON");
            entity.Property(e => e.Qsnobsoletereason)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("QSNOBSOLETEREASON");
            entity.Property(e => e.Qsnsetdesc)
                .HasMaxLength(260)
                .IsUnicode(false)
                .HasColumnName("QSNSETDESC");
            entity.Property(e => e.Qsnstpsysid)
                .HasColumnType("NUMBER")
                .HasColumnName("QSNSTPSYSID");
            entity.Property(e => e.Qsnstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("QSNSTSSVCODE");

            entity.HasOne(d => d.Qsnapprovedbyusrsys).WithMany(p => p.QuestionQsnapprovedbyusrsys)
                .HasForeignKey(d => d.Qsnapprovedbyusrsysid)
                .HasConstraintName("FK_QUESTIONS_USERS");

            entity.HasOne(d => d.Qsncreatedbyusrsys).WithMany(p => p.QuestionQsncreatedbyusrsys)
                .HasForeignKey(d => d.Qsncreatedbyusrsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QUESTIONS_USERS1");

            entity.HasOne(d => d.Qsnfrq).WithMany(p => p.Questions)
                .HasForeignKey(d => d.Qsnfrqid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QUESTIONS_FREQUENCY");

            entity.HasOne(d => d.Qsnmodifiedbyusrsys).WithMany(p => p.QuestionQsnmodifiedbyusrsys)
                .HasForeignKey(d => d.Qsnmodifiedbyusrsysid)
                .HasConstraintName("FK_QUESTIONS_USERS2");

            entity.HasOne(d => d.Qsnobsoletebyusrsys).WithMany(p => p.QuestionQsnobsoletebyusrsys)
                .HasForeignKey(d => d.Qsnobsoletebyusrsysid)
                .HasConstraintName("FK_QUESTIONS_USERS3");

            entity.HasOne(d => d.Qsnstpsys).WithMany(p => p.Questions)
                .HasForeignKey(d => d.Qsnstpsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QUESTIONS_SUBTOPICS");
        });

        modelBuilder.Entity<Questiondlclass>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("QUESTIONDLCLASS");

            entity.HasIndex(e => e.Qdldlcsysid, "IND_QUESTIONDLC_QDLDLCSYSID");

            entity.HasIndex(e => e.Qdlqsnsysid, "IND_QUESTIONDLC_QDLQSNSYSID");

            entity.Property(e => e.Qdldlcsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("QDLDLCSYSID");
            entity.Property(e => e.Qdlqsnsysid)
                .HasPrecision(18)
                .HasColumnName("QDLQSNSYSID");
            entity.Property(e => e.Qdlsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("QDLSYSID");
        });

        modelBuilder.Entity<Questionpapergeneration>(entity =>
        {
            entity.HasKey(e => e.Qpgsysid).HasName("PK_QSNGEN_QPGSYSID");

            entity.ToTable("QUESTIONPAPERGENERATION");

            entity.Property(e => e.Qpgsysid)
                .HasPrecision(18)
                .ValueGeneratedNever()
                .HasColumnName("QPGSYSID");
            entity.Property(e => e.Qpgdownloadedbyusrsysid)
                .HasPrecision(10)
                .HasColumnName("QPGDOWNLOADEDBYUSRSYSID");
            entity.Property(e => e.Qpgdownloadedon)
                .HasColumnType("DATE")
                .HasColumnName("QPGDOWNLOADEDON");
            entity.Property(e => e.Qpggeneratedon)
                .HasColumnType("DATE")
                .HasColumnName("QPGGENERATEDON");
            entity.Property(e => e.Qpggeneratedusrsysid)
                .HasPrecision(10)
                .HasColumnName("QPGGENERATEDUSRSYSID");
            entity.Property(e => e.Qpghqprefnum)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("QPGHQPREFNUM");
            entity.Property(e => e.Qpghtbdate)
                .HasColumnType("DATE")
                .HasColumnName("QPGHTBDATE");
            entity.Property(e => e.Qpghtbdlcsysid)
                .HasPrecision(10)
                .HasColumnName("QPGHTBDLCSYSID");
            entity.Property(e => e.Qpghtbtimeslot)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("QPGHTBTIMESLOT");
            entity.Property(e => e.Qpghtbtlsysid)
                .HasPrecision(10)
                .HasColumnName("QPGHTBTLSYSID");
            entity.Property(e => e.Qpgnoofcandidates)
                .HasPrecision(10)
                .HasColumnName("QPGNOOFCANDIDATES");
            entity.Property(e => e.Qpgscheduleon)
                .HasColumnType("DATE")
                .HasColumnName("QPGSCHEDULEON");
            entity.Property(e => e.Qpgstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("QPGSTSSVCODE");
        });

        modelBuilder.Entity<Questionselected>(entity =>
        {
            entity.HasKey(e => e.Qssysid).HasName("PK_QUESTIONSELECTED_QSSYSID");

            entity.ToTable("QUESTIONSELECTED");

            entity.Property(e => e.Qssysid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("QSSYSID");
            entity.Property(e => e.Qsdlcsysid)
                .HasPrecision(10)
                .HasColumnName("QSDLCSYSID");
            entity.Property(e => e.Qsqsnsysid)
                .HasPrecision(10)
                .HasColumnName("QSQSNSYSID");
            entity.Property(e => e.Qstestdate)
                .HasColumnType("DATE")
                .HasColumnName("QSTESTDATE");
            entity.Property(e => e.Qstimeslot)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("QSTIMESLOT");
        });

        modelBuilder.Entity<Questionswap>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("QUESTIONSWAP");

            entity.Property(e => e.Qsnfrqid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("QSNFRQID");
            entity.Property(e => e.Qsnserialno)
                .HasPrecision(18)
                .HasColumnName("QSNSERIALNO");
            entity.Property(e => e.Qsnstpsysid)
                .HasPrecision(18)
                .HasColumnName("QSNSTPSYSID");
            entity.Property(e => e.Qsnsysid)
                .HasPrecision(10)
                .HasColumnName("QSNSYSID");
            entity.Property(e => e.Qsnuniqno)
                .HasPrecision(18)
                .HasColumnName("QSNUNIQNO");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Rlesysid).HasName("PK_ROLES_RLESYSID");

            entity.ToTable("ROLES");

            entity.HasIndex(e => e.Rleid, "UK_ROLES_RLEID").IsUnique();

            entity.HasIndex(e => e.Rlename, "UK_ROLES_RLENAME").IsUnique();

            entity.Property(e => e.Rlesysid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("RLESYSID");
            entity.Property(e => e.Rlecreatedbyusrsysid)
                .HasPrecision(10)
                .HasColumnName("RLECREATEDBYUSRSYSID");
            entity.Property(e => e.Rlecreatedon)
                .HasColumnType("DATE")
                .HasColumnName("RLECREATEDON");
            entity.Property(e => e.Rleid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("RLEID");
            entity.Property(e => e.Rlemodifiedbyusrsysid)
                .HasPrecision(10)
                .HasColumnName("RLEMODIFIEDBYUSRSYSID");
            entity.Property(e => e.Rlemodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("RLEMODIFIEDON");
            entity.Property(e => e.Rlename)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("RLENAME");
            entity.Property(e => e.Rlestssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("RLESTSSVCODE");
        });

        modelBuilder.Entity<Stdvalue>(entity =>
        {
            entity.HasKey(e => new { e.Svcode, e.Svsvgcode }).HasName("PK_STDVALUES_SVCODE");

            entity.ToTable("STDVALUES");

            entity.Property(e => e.Svcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SVCODE");
            entity.Property(e => e.Svsvgcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SVSVGCODE");
            entity.Property(e => e.Svcreatedby)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SVCREATEDBY");
            entity.Property(e => e.Svcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("SVCREATEDON");
            entity.Property(e => e.Svdesc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SVDESC");
            entity.Property(e => e.Svmodifiedby)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SVMODIFIEDBY");
            entity.Property(e => e.Svmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("SVMODIFIEDON");
        });

        modelBuilder.Entity<Stdvaluegroup>(entity =>
        {
            entity.HasKey(e => e.Svgcode).HasName("PK_STDVALUEGROUPS_SVGCODE");

            entity.ToTable("STDVALUEGROUPS");

            entity.HasIndex(e => e.Svgdesc, "UK_STDVALUEGROUPS_SVGDESC").IsUnique();

            entity.Property(e => e.Svgcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SVGCODE");
            entity.Property(e => e.Svgcreatedby)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SVGCREATEDBY");
            entity.Property(e => e.Svgcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("SVGCREATEDON");
            entity.Property(e => e.Svgdesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SVGDESC");
            entity.Property(e => e.Svgmodifiedby)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("SVGMODIFIEDBY");
            entity.Property(e => e.Svgmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("SVGMODIFIEDON");
        });

        modelBuilder.Entity<Subtopic>(entity =>
        {
            entity.HasKey(e => e.Stpsysid).HasName("PK_SUBTOPICS_STPSYSID");

            entity.ToTable("SUBTOPICS");

            entity.HasIndex(e => e.Stpdesc, "UK_SUBTOPICS_STPDESC").IsUnique();

            entity.HasIndex(e => e.Stpid, "UK_SUBTOPICS_STPID").IsUnique();

            entity.Property(e => e.Stpsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("STPSYSID");
            entity.Property(e => e.Stpcreatedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("STPCREATEDBYUSRSYSID");
            entity.Property(e => e.Stpcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("STPCREATEDON");
            entity.Property(e => e.Stpdesc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("STPDESC");
            entity.Property(e => e.Stpid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STPID");
            entity.Property(e => e.Stplsnsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("STPLSNSYSID");
            entity.Property(e => e.Stpmodifiedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("STPMODIFIEDBYUSRSYSID");
            entity.Property(e => e.Stpmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("STPMODIFIEDON");
            entity.Property(e => e.Stpobsorsn)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("STPOBSORSN");
            entity.Property(e => e.Stpstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("STPSTSSVCODE");

            entity.HasOne(d => d.Stplsnsys).WithMany(p => p.Subtopics)
                .HasForeignKey(d => d.Stplsnsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SUBTOPICS_LESSONS");
        });

        modelBuilder.Entity<Systemaccessright>(entity =>
        {
            entity.HasKey(e => e.Sarsysid).HasName("PK_SYSTEMACCESSRIGHTS_SARSYSID");

            entity.ToTable("SYSTEMACCESSRIGHTS");

            entity.HasIndex(e => new { e.Sarmnuid, e.Sarrlesysid }, "UK_SYSTEMACCESSRIGHTS_SARMNUID").IsUnique();

            entity.Property(e => e.Sarsysid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("SARSYSID");
            entity.Property(e => e.Sarcanadd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SARCANADD");
            entity.Property(e => e.Sarcanapprove)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SARCANAPPROVE");
            entity.Property(e => e.Sarcandelete)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SARCANDELETE");
            entity.Property(e => e.Sarcanedit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SARCANEDIT");
            entity.Property(e => e.Sarcanenable)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SARCANENABLE");
            entity.Property(e => e.Sarcanobslte)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SARCANOBSLTE");
            entity.Property(e => e.Sarcreatedbyusrsysid)
                .HasPrecision(10)
                .HasColumnName("SARCREATEDBYUSRSYSID");
            entity.Property(e => e.Sarcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("SARCREATEDON");
            entity.Property(e => e.Sarmnuid)
                .HasPrecision(10)
                .HasColumnName("SARMNUID");
            entity.Property(e => e.Sarmodifiedbyusrsysid)
                .HasPrecision(10)
                .HasColumnName("SARMODIFIEDBYUSRSYSID");
            entity.Property(e => e.Sarmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("SARMODIFIEDON");
            entity.Property(e => e.Sarrlesysid)
                .HasPrecision(10)
                .HasColumnName("SARRLESYSID");

            entity.HasOne(d => d.Sarmnu).WithMany(p => p.Systemaccessrights)
                .HasForeignKey(d => d.Sarmnuid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SYSTEMACCESSRIGHTS_MENUITEM");

            entity.HasOne(d => d.Sarrlesys).WithMany(p => p.Systemaccessrights)
                .HasForeignKey(d => d.Sarrlesysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SYSTEMACCESSRIGHTS_ROLES");
        });

        modelBuilder.Entity<Systemaccessrightsoperation>(entity =>
        {
            entity.HasKey(e => e.Sosysid).HasName("PK_SYSACCRIGHTSOPR_SOSYSID");

            entity.ToTable("SYSTEMACCESSRIGHTSOPERATIONS");

            entity.Property(e => e.Sosysid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("SOSYSID");
            entity.Property(e => e.Sooprsysid)
                .HasPrecision(10)
                .HasColumnName("SOOPRSYSID");
            entity.Property(e => e.Sosarsysid)
                .HasPrecision(10)
                .HasColumnName("SOSARSYSID");
        });

        modelBuilder.Entity<Systemparameter>(entity =>
        {
            entity.HasKey(e => e.Spid).HasName("PK_SYSTEMPARAMETERS_SPID");

            entity.ToTable("SYSTEMPARAMETERS");

            entity.HasIndex(e => e.Spdesc, "UK_SYSTEMPARAMETERS_SPDESC").IsUnique();

            entity.Property(e => e.Spid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SPID");
            entity.Property(e => e.Spcreatedbyusrsysid)
                .HasPrecision(10)
                .HasColumnName("SPCREATEDBYUSRSYSID");
            entity.Property(e => e.Spcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("SPCREATEDON");
            entity.Property(e => e.Spdesc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SPDESC");
            entity.Property(e => e.Spmodifiedbyusrsysid)
                .HasPrecision(10)
                .HasColumnName("SPMODIFIEDBYUSRSYSID");
            entity.Property(e => e.Spmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("SPMODIFIEDON");
            entity.Property(e => e.Sptype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SPTYPE");
            entity.Property(e => e.Spvalue)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SPVALUE");
        });

        modelBuilder.Entity<Testcanceldtl>(entity =>
        {
            entity.HasKey(e => e.Tcdsysid).HasName("PK_TESTCANCELDTLS_TCDSYSID");

            entity.ToTable("TESTCANCELDTLS");

            entity.HasIndex(e => e.Tcdhtbsysid, "UK_TESTCANCELDTLS_TCDHTBSYSID").IsUnique();

            entity.Property(e => e.Tcdsysid)
                .HasPrecision(18)
                .HasColumnName("TCDSYSID");
            entity.Property(e => e.Tcdcancelledbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("TCDCANCELLEDBYUSRSYSID");
            entity.Property(e => e.Tcdcancelledon)
                .HasColumnType("DATE")
                .HasColumnName("TCDCANCELLEDON");
            entity.Property(e => e.Tcdhtbsysid)
                .HasPrecision(10)
                .HasColumnName("TCDHTBSYSID");
            entity.Property(e => e.Tcdreasons)
                .IsUnicode(false)
                .HasColumnName("TCDREASONS");

            entity.HasOne(d => d.Tcdcancelledbyusrsys).WithMany(p => p.Testcanceldtls)
                .HasForeignKey(d => d.Tcdcancelledbyusrsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TESTCANCELDTLS_USERS");

            entity.HasOne(d => d.Tcdhtbsys).WithOne(p => p.Testcanceldtl)
                .HasForeignKey<Testcanceldtl>(d => d.Tcdhtbsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TESTCANCELDTLS_HQTESTBOOKIN");
        });

        modelBuilder.Entity<Testlocation>(entity =>
        {
            entity.HasKey(e => e.Tlsysid).HasName("PK_TESTLOCATIONS_TLSYSID");

            entity.ToTable("TESTLOCATIONS");

            entity.HasIndex(e => e.Tlcode, "UK_TESTLOCATIONS_TLCODE").IsUnique();

            entity.HasIndex(e => e.Tlname, "UK_TESTLOCATIONS_TLNAME").IsUnique();

            entity.Property(e => e.Tlsysid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("TLSYSID");
            entity.Property(e => e.Tlcode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("TLCODE");
            entity.Property(e => e.Tlcreatedby)
                .HasPrecision(10)
                .HasColumnName("TLCREATEDBY");
            entity.Property(e => e.Tlcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("TLCREATEDON");
            entity.Property(e => e.Tldblinkname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TLDBLINKNAME");
            entity.Property(e => e.Tlhastouchscreen)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("TLHASTOUCHSCREEN");
            entity.Property(e => e.Tlname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TLNAME");
        });

        modelBuilder.Entity<Testtemplate>(entity =>
        {
            entity.HasKey(e => e.Ttdlcsysid).HasName("PK_TESTTEMPLATES_TTDLCSYSID");

            entity.ToTable("TESTTEMPLATES");

            entity.Property(e => e.Ttdlcsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("TTDLCSYSID");
            entity.Property(e => e.Ttapprovedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("TTAPPROVEDBYUSRSYSID");
            entity.Property(e => e.Ttapprovedon)
                .HasColumnType("DATE")
                .HasColumnName("TTAPPROVEDON");
            entity.Property(e => e.Ttcreatedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("TTCREATEDBYUSRSYSID");
            entity.Property(e => e.Ttcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("TTCREATEDON");
            entity.Property(e => e.Ttmaxduration)
                .HasPrecision(2)
                .HasColumnName("TTMAXDURATION");
            entity.Property(e => e.Ttmaxlatetime)
                .HasPrecision(2)
                .HasColumnName("TTMAXLATETIME");
            entity.Property(e => e.Ttmaxleavetime)
                .HasPrecision(2)
                .HasColumnName("TTMAXLEAVETIME");
            entity.Property(e => e.Ttmaxquestion)
                .HasPrecision(2)
                .HasColumnName("TTMAXQUESTION");
            entity.Property(e => e.Ttmodifiedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("TTMODIFIEDBYUSRSYSID");
            entity.Property(e => e.Ttmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("TTMODIFIEDON");
            entity.Property(e => e.Ttpassmark)
                .HasPrecision(2)
                .HasColumnName("TTPASSMARK");
            entity.Property(e => e.Ttstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("TTSTSSVCODE");
            entity.Property(e => e.Tttotmark)
                .HasPrecision(2)
                .HasColumnName("TTTOTMARK");
        });

        modelBuilder.Entity<Theorytestcancelledview>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("THEORYTESTCANCELLEDVIEW");

            entity.Property(e => e.Cndage)
                .HasPrecision(2)
                .HasColumnName("CNDAGE");
            entity.Property(e => e.Cndbirthdate)
                .HasColumnType("DATE")
                .HasColumnName("CNDBIRTHDATE");
            entity.Property(e => e.Cndid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CNDID");
            entity.Property(e => e.Cndname)
                .HasMaxLength(61)
                .IsUnicode(false)
                .HasColumnName("CNDNAME");
            entity.Property(e => e.Dlccode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DLCCODE");
            entity.Property(e => e.Dlcdesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DLCDESC");
            entity.Property(e => e.Gender)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("GENDER");
            entity.Property(e => e.Htbdate)
                .HasColumnType("DATE")
                .HasColumnName("HTBDATE");
            entity.Property(e => e.Htbtimeslot)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("HTBTIMESLOT");
            entity.Property(e => e.Htbtlsysid)
                .HasPrecision(10)
                .HasColumnName("HTBTLSYSID");
            entity.Property(e => e.Tcdcancelledbyusrsysid)
                .HasPrecision(18)
                .HasColumnName("TCDCANCELLEDBYUSRSYSID");
            entity.Property(e => e.Tcdcancelledon)
                .HasColumnType("DATE")
                .HasColumnName("TCDCANCELLEDON");
            entity.Property(e => e.Tcdhtbsysid)
                .HasPrecision(18)
                .HasColumnName("TCDHTBSYSID");
            entity.Property(e => e.Tcdreasons)
                .IsUnicode(false)
                .HasColumnName("TCDREASONS");
            entity.Property(e => e.Tcdsysid)
                .HasPrecision(18)
                .HasColumnName("TCDSYSID");
            entity.Property(e => e.Tlcode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("TLCODE");
            entity.Property(e => e.Tlname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TLNAME");
        });

        modelBuilder.Entity<Theorytestresultsview>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("THEORYTESTRESULTSVIEW");

            entity.Property(e => e.Cndage)
                .HasPrecision(2)
                .HasColumnName("CNDAGE");
            entity.Property(e => e.Cndbirthdate)
                .HasColumnType("DATE")
                .HasColumnName("CNDBIRTHDATE");
            entity.Property(e => e.Cndid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CNDID");
            entity.Property(e => e.Cndname)
                .HasMaxLength(61)
                .IsUnicode(false)
                .HasColumnName("CNDNAME");
            entity.Property(e => e.Cndsysid)
                .HasPrecision(18)
                .HasColumnName("CNDSYSID");
            entity.Property(e => e.Dlccode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DLCCODE");
            entity.Property(e => e.Dlcdesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DLCDESC");
            entity.Property(e => e.Examinername)
                .HasMaxLength(61)
                .IsUnicode(false)
                .HasColumnName("EXAMINERNAME");
            entity.Property(e => e.Gender)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("GENDER");
            entity.Property(e => e.Hqpcndpresent)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPCNDPRESENT");
            entity.Property(e => e.Hqpcorrectans)
                .HasPrecision(2)
                .HasColumnName("HQPCORRECTANS");
            entity.Property(e => e.Hqpduplicateissued)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPDUPLICATEISSUED");
            entity.Property(e => e.Hqpexaminerusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("HQPEXAMINERUSRSYSID");
            entity.Property(e => e.Hqphtbsysid)
                .HasPrecision(10)
                .HasColumnName("HQPHTBSYSID");
            entity.Property(e => e.Hqpresult)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HQPRESULT");
            entity.Property(e => e.Hqpresultserialno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HQPRESULTSERIALNO");
            entity.Property(e => e.Hqpstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("HQPSTSSVCODE");
            entity.Property(e => e.Hqpsysid)
                .HasPrecision(18)
                .HasColumnName("HQPSYSID");
            entity.Property(e => e.Hqptotquestions)
                .HasPrecision(2)
                .HasColumnName("HQPTOTQUESTIONS");
            entity.Property(e => e.Hqpwrongans)
                .HasPrecision(2)
                .HasColumnName("HQPWRONGANS");
            entity.Property(e => e.Htbcndsysid)
                .HasPrecision(18)
                .HasColumnName("HTBCNDSYSID");
            entity.Property(e => e.Htbdate)
                .HasColumnType("DATE")
                .HasColumnName("HTBDATE");
            entity.Property(e => e.Htbdlcsysid)
                .HasPrecision(10)
                .HasColumnName("HTBDLCSYSID");
            entity.Property(e => e.Htbtimeslot)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("HTBTIMESLOT");
            entity.Property(e => e.Htbtlsysid)
                .HasPrecision(10)
                .HasColumnName("HTBTLSYSID");
            entity.Property(e => e.Ntydesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NTYDESC");
            entity.Property(e => e.Tlcode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("TLCODE");
            entity.Property(e => e.Tlname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TLNAME");
            entity.Property(e => e.Tlsysid)
                .HasPrecision(10)
                .HasColumnName("TLSYSID");
            entity.Property(e => e.Ttpassmark)
                .HasPrecision(2)
                .HasColumnName("TTPASSMARK");
            entity.Property(e => e.Usrpoid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("USRPOID");
        });

        modelBuilder.Entity<Ttlesson>(entity =>
        {
            entity.HasKey(e => e.Ttlsysid).HasName("PK_TTLESSONS_TTLSYSID");

            entity.ToTable("TTLESSONS");

            entity.Property(e => e.Ttlsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("TTLSYSID");
            entity.Property(e => e.Maxquestions)
                .HasPrecision(2)
                .HasColumnName("MAXQUESTIONS");
            entity.Property(e => e.Minquestions)
                .HasPrecision(2)
                .HasColumnName("MINQUESTIONS");
            entity.Property(e => e.Ttlcreatedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("TTLCREATEDBYUSRSYSID");
            entity.Property(e => e.Ttlcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("TTLCREATEDON");
            entity.Property(e => e.Ttllsnsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("TTLLSNSYSID");
            entity.Property(e => e.Ttlmodifiedbyusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("TTLMODIFIEDBYUSRSYSID");
            entity.Property(e => e.Ttlmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("TTLMODIFIEDON");
            entity.Property(e => e.Ttlttdlcsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("TTLTTDLCSYSID");

            entity.HasOne(d => d.Ttlcreatedbyusrsys).WithMany(p => p.TtlessonTtlcreatedbyusrsys)
                .HasForeignKey(d => d.Ttlcreatedbyusrsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TTLESSONS_USERS");

            entity.HasOne(d => d.Ttllsnsys).WithMany(p => p.Ttlessons)
                .HasForeignKey(d => d.Ttllsnsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TTLESSONS_LESSONS");

            entity.HasOne(d => d.Ttlmodifiedbyusrsys).WithMany(p => p.TtlessonTtlmodifiedbyusrsys)
                .HasForeignKey(d => d.Ttlmodifiedbyusrsysid)
                .HasConstraintName("FK_TTLESSONS_USERS1");

            entity.HasOne(d => d.Ttlttdlcsys).WithMany(p => p.Ttlessons)
                .HasForeignKey(d => d.Ttlttdlcsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TTLESSONS_TESTTEMPLATES");
        });

        modelBuilder.Entity<Uploadtestresult>(entity =>
        {
            entity.HasKey(e => e.Utrsysid).HasName("UPLOADTESTRESULT_PK");

            entity.ToTable("UPLOADTESTRESULT");

            entity.Property(e => e.Utrsysid)
                .HasPrecision(18)
                .HasColumnName("UTRSYSID");
            entity.Property(e => e.Utrhqprefnum)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("UTRHQPREFNUM");
            entity.Property(e => e.Utrhtbdate)
                .HasColumnType("DATE")
                .HasColumnName("UTRHTBDATE");
            entity.Property(e => e.Utrhtbdlcsysid)
                .HasPrecision(10)
                .HasColumnName("UTRHTBDLCSYSID");
            entity.Property(e => e.Utrhtbtimeslot)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("UTRHTBTIMESLOT");
            entity.Property(e => e.Utrhtbtlsysid)
                .HasPrecision(10)
                .HasColumnName("UTRHTBTLSYSID");
            entity.Property(e => e.Utrnoofcandidates)
                .HasPrecision(10)
                .HasColumnName("UTRNOOFCANDIDATES");
            entity.Property(e => e.Utrstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("UTRSTSSVCODE");
            entity.Property(e => e.Utruploadedon)
                .HasColumnType("DATE")
                .HasColumnName("UTRUPLOADEDON");
            entity.Property(e => e.Utruploadedusrsysid)
                .HasPrecision(10)
                .HasColumnName("UTRUPLOADEDUSRSYSID");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Usrsysid).HasName("PK_USERS_USRSYSID");

            entity.ToTable("USERS");

            entity.HasIndex(e => e.Usrid, "UK_USERS_USRID").IsUnique();

            entity.Property(e => e.Usrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("USRSYSID");
            entity.Property(e => e.Usraccesstl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("USRACCESSTL");
            entity.Property(e => e.Usrcreatedbysysid)
                .HasPrecision(10)
                .HasColumnName("USRCREATEDBYSYSID");
            entity.Property(e => e.Usrcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("USRCREATEDON");
            entity.Property(e => e.Usrfirstname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("USRFIRSTNAME");
            entity.Property(e => e.Usrflg)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("USRFLG");
            entity.Property(e => e.Usrid)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("USRID");
            entity.Property(e => e.Usrmodifiedbysysid)
                .HasPrecision(10)
                .HasColumnName("USRMODIFIEDBYSYSID");
            entity.Property(e => e.Usrmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("USRMODIFIEDON");
            entity.Property(e => e.Usrpassword)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("USRPASSWORD");
            entity.Property(e => e.Usrpoid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("USRPOID");
            entity.Property(e => e.Usrstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("USRSTSSVCODE");
            entity.Property(e => e.Usrsurname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("USRSURNAME");
            entity.Property(e => e.Usrtlsysid)
                .HasPrecision(10)
                .HasColumnName("USRTLSYSID");
        });

        modelBuilder.Entity<Userrole>(entity =>
        {
            entity.HasKey(e => e.Ursysid).HasName("PK_USERROLES_URSYSID");

            entity.ToTable("USERROLES");

            entity.Property(e => e.Ursysid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("URSYSID");
            entity.Property(e => e.Urcreatedbyusrsysid)
                .HasPrecision(10)
                .HasColumnName("URCREATEDBYUSRSYSID");
            entity.Property(e => e.Urcreatedon)
                .HasColumnType("DATE")
                .HasColumnName("URCREATEDON");
            entity.Property(e => e.Urmodifiedbyusrsysid)
                .HasPrecision(10)
                .HasColumnName("URMODIFIEDBYUSRSYSID");
            entity.Property(e => e.Urmodifiedon)
                .HasColumnType("DATE")
                .HasColumnName("URMODIFIEDON");
            entity.Property(e => e.Urrlesysid)
                .HasPrecision(10)
                .HasColumnName("URRLESYSID");
            entity.Property(e => e.Urusrsysid)
                .HasColumnType("NUMBER(38)")
                .HasColumnName("URUSRSYSID");

            entity.HasOne(d => d.Urrlesys).WithMany(p => p.Userroles)
                .HasForeignKey(d => d.Urrlesysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_USERROLES_ROLES");

            entity.HasOne(d => d.Urusrsys).WithMany(p => p.Userroles)
                .HasForeignKey(d => d.Urusrsysid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_USERROLES_USERS");
        });

        modelBuilder.Entity<Vprintquestionpaper>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VPRINTQUESTIONPAPERS");

            entity.Property(e => e.Dlccode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("DLCCODE");
            entity.Property(e => e.Englishqps)
                .HasColumnType("NUMBER")
                .HasColumnName("ENGLISHQPS");
            entity.Property(e => e.Hqprefnum)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("HQPREFNUM");
            entity.Property(e => e.Hqpstssvcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("HQPSTSSVCODE");
            entity.Property(e => e.Hqpsysid)
                .HasPrecision(18)
                .HasColumnName("HQPSYSID");
            entity.Property(e => e.Htbdate)
                .HasColumnType("DATE")
                .HasColumnName("HTBDATE");
            entity.Property(e => e.Htbtimeslot)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("HTBTIMESLOT");
            entity.Property(e => e.Illiterate)
                .HasColumnType("NUMBER")
                .HasColumnName("ILLITERATE");
            entity.Property(e => e.Literate)
                .HasColumnType("NUMBER")
                .HasColumnName("LITERATE");
            entity.Property(e => e.Nocnd)
                .HasColumnType("NUMBER")
                .HasColumnName("NOCND");
            entity.Property(e => e.Setswanaqps)
                .HasColumnType("NUMBER")
                .HasColumnName("SETSWANAQPS");
            entity.Property(e => e.Svcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SVCODE");
            entity.Property(e => e.Tlsysid)
                .HasPrecision(10)
                .HasColumnName("TLSYSID");
        });

        modelBuilder.Entity<Weeklytestresult>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WEEKLYTESTRESULT");

            entity.Property(e => e.Wtrad1)
                .HasPrecision(10)
                .HasDefaultValueSql("0")
                .HasColumnName("WTRAD1");
            entity.Property(e => e.Wtrad2)
                .HasPrecision(10)
                .HasDefaultValueSql("0")
                .HasColumnName("WTRAD2");
            entity.Property(e => e.Wtrad3)
                .HasPrecision(10)
                .HasDefaultValueSql("0")
                .HasColumnName("WTRAD3");
            entity.Property(e => e.Wtrad4)
                .HasPrecision(10)
                .HasDefaultValueSql("0")
                .HasColumnName("WTRAD4");
            entity.Property(e => e.Wtrad5)
                .HasPrecision(10)
                .HasDefaultValueSql("0")
                .HasColumnName("WTRAD5");
            entity.Property(e => e.Wtrad6)
                .HasPrecision(10)
                .HasDefaultValueSql("0\n   ")
                .HasColumnName("WTRAD6");
            entity.Property(e => e.Wtrdate1)
                .HasPrecision(10)
                .HasColumnName("WTRDATE1");
            entity.Property(e => e.Wtrdate2)
                .HasPrecision(10)
                .HasColumnName("WTRDATE2");
            entity.Property(e => e.Wtrdate3)
                .HasPrecision(10)
                .HasColumnName("WTRDATE3");
            entity.Property(e => e.Wtrdate4)
                .HasPrecision(10)
                .HasColumnName("WTRDATE4");
            entity.Property(e => e.Wtrdate5)
                .HasPrecision(10)
                .HasColumnName("WTRDATE5");
            entity.Property(e => e.Wtrexaminername)
                .HasMaxLength(61)
                .IsUnicode(false)
                .HasColumnName("WTREXAMINERNAME");
            entity.Property(e => e.Wtrexaminerpoid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("WTREXAMINERPOID");
            entity.Property(e => e.Wtrexaminersysid)
                .HasPrecision(10)
                .HasColumnName("WTREXAMINERSYSID");
            entity.Property(e => e.Wtrfromdate)
                .HasColumnType("DATE")
                .HasColumnName("WTRFROMDATE");
            entity.Property(e => e.Wtrmainhead)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WTRMAINHEAD");
            entity.Property(e => e.Wtrsubhead)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("WTRSUBHEAD");
            entity.Property(e => e.Wtrsysid)
                .HasPrecision(18)
                .ValueGeneratedOnAdd()
                .HasColumnName("WTRSYSID");
            entity.Property(e => e.Wtrtlcode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("WTRTLCODE");
            entity.Property(e => e.Wtrtlname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("WTRTLNAME");
            entity.Property(e => e.Wtrtlsysid)
                .HasPrecision(18)
                .HasColumnName("WTRTLSYSID");
            entity.Property(e => e.Wtrtodate)
                .HasColumnType("DATE")
                .HasColumnName("WTRTODATE");
        });
        modelBuilder.HasSequence("DTTS_TESTRESULTS_SYSID");
        modelBuilder.HasSequence("DUPLICATERESULT_DTRSYSID");
        modelBuilder.HasSequence("HQLOGONSLIPS_HQLSYSID");
        modelBuilder.HasSequence("HQQPPRINT_HQPPSYSID");
        modelBuilder.HasSequence("HQQPRINTDTLS_HQQPDSYSID");
        modelBuilder.HasSequence("HQTREPRINTDTLS_HQTRSYSID");
        modelBuilder.HasSequence("HQTRESTARTDTLS_HQTRSYSID");
        modelBuilder.HasSequence("LOGDTLS_LOGNUM");
        modelBuilder.HasSequence("QSNREVDTLS_SYSID");
        modelBuilder.HasSequence("QSNREVIEWS_HQSYSID");
        modelBuilder.HasSequence("TESTCANCELDTLS_TCDSYSID");
        modelBuilder.HasSequence("UPLOAD_UTRSYSID");
        modelBuilder.HasSequence("WEEKLYTESTRESULT_WTRSYSID");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
