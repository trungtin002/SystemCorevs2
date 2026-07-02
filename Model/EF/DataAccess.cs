namespace Model.EF
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class DataAccess : DbContext
    {
        public DataAccess()
            : base("name=DataAccess")
        {
        }
        public virtual DbSet<SoftwareRequest> SoftwareRequests { get; set; }
        public virtual DbSet<AssetItem> AssetItems { get; set; }
        public virtual DbSet<AssetComponer> AssetComponers { get; set; }
        public virtual DbSet<M4MRequest3Lot> M4MRequest3Lots { get; set; }
        public virtual DbSet<Asset> Assets { get; set; }
        public virtual DbSet<AssetMove> AssetMoves { get; set; }
        public virtual DbSet<CRMProjectWBS> CRMProjectWBSs { get; set; }
        public virtual DbSet<DefectHandling> DefectHandlings { get; set; }
        public virtual DbSet<ProjectProduct> ProjectProducts { get; set; }
        public virtual DbSet<MapDevice> MapDevices { get; set; }
        public virtual DbSet<CRMCustomerNDA> CRMCustomerNDAs { get; set; }
        public virtual DbSet<FactoryMaps> FactoryMaps { get; set; }
        public virtual DbSet<PInOutCustomer> PInOutCustomers { get; set; }
        public virtual DbSet<DetailPInOutCus> DetailPInOutCus { get; set; }
        public virtual DbSet<Mold1> Mold1s { get; set; }
        public virtual DbSet<ItemSimilar> ItemSimilars { get; set; }
        public virtual DbSet<MoldRepair> MoldRepairs { get; set; }
        public virtual DbSet<MoldAndProduct> MoldAndProducts { get; set; }
        public virtual DbSet<MoldHisShot> MoldHisShots { get; set; }
        public virtual DbSet<MoldMaintenance> MoldMaintenances { get; set; }
        public virtual DbSet<CRMVisitCus> CRMVisitCuses { get; set; }
        public virtual DbSet<M4MCheck> M4MChecks { get; set; }
        public virtual DbSet<M4MPropose> M4MProposes { get; set; }
        public virtual DbSet<M4MQuestion> M4MQuestions { get; set; }
        public virtual DbSet<M4MRequest> M4MRequests { get; set; }
        public virtual DbSet<LogHistory> LogHistories { get; set; }
        public virtual DbSet<CILSetUp> CILSetUps {  get; set; }
        public virtual DbSet<CILSchedule> CILSchedules { get; set; }
        public virtual DbSet<CILDevice> CILDevices { get; set; }
        public virtual DbSet<Factory> Factorys { get; set; }
        public virtual DbSet<ContractSign> ContractSigns { get; set; }
        public virtual DbSet<TimeSheet2> TimeSheet2s { get; set; }
        public virtual DbSet<Visit> Visits { get; set; }
        public virtual DbSet<TicketIT> TicketITs { get; set; }
        public virtual DbSet<DocumentCoreComment> DocumentCoreComments { get; set; }
        public virtual DbSet<DocumentCore> DocumentCores { get; set; }
        public virtual DbSet<DocumentCoreOfficial> DocumentCoreOfficials { get; set; }
        public virtual DbSet<DocumentCoreGroup> DocumentCoreGroups { get; set; }
        public virtual DbSet<DocumentCoreOfficialItem> DocumentCoreOfficialItems { get; set; }
        public virtual DbSet<CheckINOUT> CheckINOUTs { get; set; }

        public virtual DbSet<MoldInfo> MoldInfos { get; set; }
        public virtual DbSet<DetailCO> DetailCOs { get; set; }
        public virtual DbSet<CustomerOrder> CustomerOrders { get; set; }
        public virtual DbSet<CenterLineRecord> CenterLineRecords { get; set; }
        public virtual DbSet<CenterLineDetail> CenterLineDetails { get; set; }
        public virtual DbSet<CenterLineHeader> CenterLineHeaders { get; set; }
        public virtual DbSet<ProposalBusinessTrip> ProposalBusinessTrips { get; set; }
        public virtual DbSet<DocumentSign> DocumentSigns { get; set; }
        public virtual DbSet<DocumentSign_Pos> DocumentSign_Poss { get; set; }
        public virtual DbSet<DocumentSign_Role> DocumentSign_Roles { get; set; }
        public virtual DbSet<DocumentSign_Sign> DocumentSign_Signs { get; set; }
        public virtual DbSet<PDF> PDFs { get; set; }
        public virtual DbSet<PDF_Approve> PDF_Approves { get; set; }
        public virtual DbSet<PDF_Role> PDF_Roles { get; set; }
        public virtual DbSet<PDF_Signature> PDF_Signatures { get; set; }
        public virtual DbSet<PersonalTranfer> PersonalTranfers { get; set; }
        public virtual DbSet<RecordMaterialP> RecordMaterialPs { get; set; }
        public virtual DbSet<CheckIn> CheckIns { get; set; }
        public virtual DbSet<PersonalKPI> PersonalKPIs { get; set; }
        public virtual DbSet<BOMApprove> BOMApproves { get; set; }
        public virtual DbSet<FolderImageItem> FolderImageItems { get; set; }
        public virtual DbSet<FolderImage> FolderImages { get; set; }
        public virtual DbSet<P5SCheck> P5SChecks { get; set; }
        public virtual DbSet<P5SDefect> P5SDefects { get; set; }
        public virtual DbSet<P5SPoint> P5SPoints { get; set; }
        public virtual DbSet<P5SArea> P5SAreas { get; set; }
        public virtual DbSet<P5SDefectType> P5SDefectTypes { get; set; }
        public virtual DbSet<P5SZone> P5SZones { get; set; }
        public virtual DbSet<PTE_baocomC> PTE_baocomCs { get; set; }
        public virtual DbSet<ExamAchievement> ExamAchievements { get; set; }
        public virtual DbSet<ExamAction> ExamActions { get; set; }
        public virtual DbSet<ExamAnswer> ExamAnswers { get; set; }
        public virtual DbSet<ExamQuestion> ExamQuestions { get; set; }
        public virtual DbSet<ExamSet> ExamSets { get; set; }
        public virtual DbSet<Exam> Exams { get; set; }
        public virtual DbSet<Processing_EN_QC> Processing_EN_QCs { get; set; }
        public virtual DbSet<Processing_EN_SX> Processing_EN_SXs { get; set; }
        public virtual DbSet<Processing_EN_TK> Processing_EN_TKs { get; set; }
        public virtual DbSet<Processing_KH_QC> Processing_KH_QCs { get; set; }
        public virtual DbSet<Processing_KH_SX> Processing_KH_SXs { get; set; }
        public virtual DbSet<Processing_KH_TK> Processing_KH_TKs { get; set; }
        public virtual DbSet<Processing_SN_QC> Processing_SN_QCs { get; set; }
        public virtual DbSet<Processing_SN_SX> Processing_SN_SXs { get; set; }
        public virtual DbSet<Processing_SN_TK> Processing_SN_TKs { get; set; }
        public virtual DbSet<Processing_XI_QC> Processing_XI_QCs { get; set; }
        public virtual DbSet<Processing_XI_SX> Processing_XI_SXs { get; set; }
        public virtual DbSet<Processing_XI_TK> Processing_XI_TKs { get; set; }
        public virtual DbSet<ProcessItemCustomer> ProcessItemCustomers { get; set; }
        public virtual DbSet<ProcessOperation> ProcessOperations { get; set; }
        public virtual DbSet<ProcessOpeTask> ProcessOpeTasks { get; set; }
        public virtual DbSet<ProcessPermission> ProcessPermissions { get; set; }
        public virtual DbSet<ProcessRequest> ProcessRequests { get; set; }
        public virtual DbSet<ProcessRequestForm> ProcessRequestForms { get; set; }
        public virtual DbSet<BOS> BOSs { get; set; }
        public virtual DbSet<BOSAction> BOSActions { get; set; }
        public virtual DbSet<BOSContent> BOSContents { get; set; }
        public virtual DbSet<BOSDept> BOSDepts { get; set; }
        public virtual DbSet<CRMQuotationFile> CRMQuotationFiles { get; set; }
        public virtual DbSet<MaterialUsed> MaterialUseds { get; set; }
        public virtual DbSet<ItemTechDocument> ItemTechDocuments { get; set; }
        public virtual DbSet<ItemImage> ItemImages { get; set; }
        public virtual DbSet<AccountOther> AccountOthers { get; set; }
        public virtual DbSet<ItemRequest> ItemRequests { get; set; }
        public virtual DbSet<ItemType> ItemTypes { get; set; }
        public virtual DbSet<WordSynonym> WordSynonyms { get; set; }
        public virtual DbSet<SFTP> SFTPs { get; set; }
        public virtual DbSet<SFTPLog> SFTPLogs { get; set; }
        public virtual DbSet<SFTPPermission> SFTPPermissions { get; set; }
        public virtual DbSet<DetailGRN> DetailGRNs { get; set; }
        public virtual DbSet<GRN> GRNs { get; set; }
        public virtual DbSet<GRNCost> GRNCosts { get; set; }
        public virtual DbSet<ItemStockMinMax> ItemStockMinMaxs { get; set; }
        public virtual DbSet<DetailPO> DetailPOs { get; set; }
        public virtual DbSet<TimeSheet> TimeSheets { get; set; }
        public virtual DbSet<TodoList> TodoLists { get; set; }
        public virtual DbSet<Tag> Tags { get; set; }
        public virtual DbSet<Note> Notes { get; set; }
        public virtual DbSet<ProposalLeaveType> ProposalLeaveTypes { get; set; }
        public virtual DbSet<MindMap> MindMaps { get; set; }
        public virtual DbSet<CRMQuotationOper> CRMQuotationOpers { get; set; }
        public virtual DbSet<CRMQuotationP> CRMQuotationPs { get; set; }
        public virtual DbSet<CRMQuotationDetail> CRMQuotationDetails { get; set; }
        public virtual DbSet<DDS_Alignment> DDS_Alignments { get; set; }
        public virtual DbSet<DDS_Detail> DDS_Details { get; set; }
        public virtual DbSet<DDS_DMS> DDS_DMSs { get; set; }
        public virtual DbSet<DDS_Factory> DDS_Factorys { get; set; }
        public virtual DbSet<DDS_Line> DDS_Lines { get; set; }
        public virtual DbSet<DDS_Measurse> DDS_Measurses { get; set; }
        public virtual DbSet<DDS_Problem> DDS_Problems { get; set; }
        public virtual DbSet<DDS_Target> DDS_Targets { get; set; }
        public virtual DbSet<SetFactory> SetFactorys { get; set; }
        public virtual DbSet<RecordMaterial> RecordMaterials { get; set; }
        public virtual DbSet<CommentAll> CommentAlls { get; set; }     
        public virtual DbSet<MenuIcon> MenuIcons { get; set; }
        public virtual DbSet<ItemGroup> ItemGroups { get; set; }
        public virtual DbSet<UnitofMeasure> UnitofMeasures { get; set; }
        public virtual DbSet<ProductCode> ProductCodes { get; set; }
        public virtual DbSet<DetailRFQ> DetailRFQs { get; set; }
        public virtual DbSet<RFOperation> RFOperations { get; set; }
        public virtual DbSet<CMMSCategory> CMMSCategories { get; set; }
        public virtual DbSet<CMMSItem> CMMSItems { get; set; }
        public virtual DbSet<CMMSPerform> CMMSPerforms { get; set; }
        public virtual DbSet<CMMSPlan> CMMSPlans { get; set; }
        public virtual DbSet<Notification> Notifications { get; set; }
        public virtual DbSet<CRMScheduleM> CRMScheduleMs { get; set; }
        public virtual DbSet<InfoCom> InfoComs { get; set; }
        public virtual DbSet<CRMRevenue> CRMRevenues { get; set; }
        public virtual DbSet<CRMCustomer> CRMCustomers { get; set; }
        public virtual DbSet<CRMHisExchange> CRMHisExchanges { get; set; }
        public virtual DbSet<CRMRestaurant> CRMRestaurants { get; set; }
        public virtual DbSet<CRMContact> CRMContacts { get; set; }

        public virtual DbSet<DeviceTypeError> DeviceTypeErrors { get; set; }
        public virtual DbSet<DeviceFix> DeviceFixs { get; set; }
        public virtual DbSet<Problem> Problems { get; set; }
        public virtual DbSet<TaskItem> TaskItems { get; set; }
        public virtual DbSet<SiteMap> SiteMaps { get; set; }
        public virtual DbSet<ItemPriceKH> ItemPriceKHs { get; set; }
        public virtual DbSet<ProjectFile> ProjectFiles { get; set; }
        public virtual DbSet<ServiceCar> ServiceCars { get; set; }
        public virtual DbSet<ProposalSCar> ProposalSCars { get; set; }
        public virtual DbSet<DocumentPosition> DocumentPositions { get; set; }
        public virtual DbSet<DocumentPersonal> DocumentPersonals { get; set; }
        public virtual DbSet<CostCenter> CostCenters { get; set; }
        public virtual DbSet<CostElement> CostElements { get; set; }
        public virtual DbSet<CRMQuotation> CRMQuotations { get; set; }
        public virtual DbSet<DeviceType> DeviceTypes { get; set; }
        public virtual DbSet<DeviceHandover> DeviceHandovers { get; set; }
        public virtual DbSet<Device> Devices { get; set; }
        public virtual DbSet<DetailPInOut> DetailPInOuts { get; set; }
        public virtual DbSet<PInOut> PInOuts { get; set; }
        public virtual DbSet<ItemPacking> ItemPackings { get; set; }
        public virtual DbSet<DetailPTMAuto> DetailPTMAutos { get; set; }
        public virtual DbSet<Config> Configs { get; set; }
        public virtual DbSet<TrainingPlan> TrainingPlans { get; set; }
        public virtual DbSet<TrainingExamPlan> TrainingExamPlans { get; set; }
        public virtual DbSet<TrainingSubject> TrainingSubjects { get; set; }
        public virtual DbSet<Resignation> Resignations { get; set; }
        public virtual DbSet<StepProduction> StepProductions { get; set; }
        public virtual DbSet<RecordProductionNG> RecordProductionNGs { get; set; }
        public virtual DbSet<NGMode> NGModes { get; set; }
        public virtual DbSet<RecordProduction> RecordProductions { get; set; }
        public virtual DbSet<Planing> Planings { get; set; }
        public virtual DbSet<Disciplined> Disciplineds { get; set; }
        public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public virtual DbSet<DetailPTM> DetailPTMs { get; set; }
        public virtual DbSet<ProposalToMaterial> ProposalToMaterials { get; set; }
        public virtual DbSet<T5SZone> T5SZones { get; set; }
        public virtual DbSet<T5SArea> T5SAreas { get; set; }
        public virtual DbSet<T5SDefect> T5SDefects { get; set; }
        public virtual DbSet<JobDesc> JobDescs { get; set; }
        public virtual DbSet<Training> Trainings { get; set; }
        public virtual DbSet<DetailTraining> DetailTrainings { get; set; }
        public virtual DbSet<Education> Educations { get; set; }
        public virtual DbSet<ProposalLeave> ProposalLeaves { get; set; }
        public virtual DbSet<ChecklistItem> ChecklistItems { get; set; }
        public virtual DbSet<ChecklistQuestion> ChecklistQuestions { get; set; }
        public virtual DbSet<ChecklistForm> ChecklistForms { get; set; }
        public virtual DbSet<Task> Tasks { get; set; }
        public virtual DbSet<Project> Projects { get; set; }
        public virtual DbSet<ProjectMember> ProjectMembers { get; set; }
        public virtual DbSet<WorkCenter> WorkCenters { get; set; }
        public virtual DbSet<PersonalTool> PersonalTools { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<ProductType> ProductTypes { get; set; }
        public virtual DbSet<Candidate> Candidates { get; set; }
        public virtual DbSet<Competence> Competences { get; set; }
        public virtual DbSet<MatrixCompetence> MatrixCompetences { get; set; }
        public virtual DbSet<PersonalCompetence> PersonalCompetences { get; set; }
        public virtual DbSet<Position> Positions { get; set; }
        public virtual DbSet<ItemPrice> ItemPrices { get; set; }
        public virtual DbSet<Vendor> Vendors { get; set; }
        public virtual DbSet<Dictionary> Dictionarys { get; set; }
        public virtual DbSet<HDLD> HDLDs { get; set; }
        public virtual DbSet<HDLDType> HDLDTypes { get; set; }
        public virtual DbSet<Permission> Permissions { get; set; }
        public virtual DbSet<AcademicLevel> AcademicLevels { get; set; }
        public virtual DbSet<City> Citys { get; set; }
        public virtual DbSet<PersonalGroup> PersonalGroups { get; set; }
        public virtual DbSet<Personal> Personals { get; set; }
        public virtual DbSet<Comment> Comments { get; set; }
        public virtual DbSet<CategoryDocument> CategoryDocuments { get; set; }
        public virtual DbSet<Document> Documents { get; set; }
        public virtual DbSet<CategoryQuestion> CategoryQuestions { get; set; }
        public virtual DbSet<Question> Questions { get; set; }
        public virtual DbSet<DetailQuestion> DetailQuestions { get; set; }
        public virtual DbSet<TestQuestion> TestQuestions { get; set; }
        public virtual DbSet<DetailTestQuestion> DetailTestQuestions { get; set; }
        public virtual DbSet<DetailDoTestQuestion> DetailDoTestQuestions { get; set; }
        public virtual DbSet<DoTestQuestion> DoTestQuestions { get; set; }
        public virtual DbSet<MinutesMeeting> MinutesMeetings { get; set; }
        public virtual DbSet<DetailMinutesMeeting> DetailMinutesMeetings { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<MMRate> MMRates { get; set; }
        public virtual DbSet<AllRate> AllRates { get; set; }
        public virtual DbSet<Item> Items { get; set; }
        public virtual DbSet<BOMItem> BOMItems { get; set; }
        public virtual DbSet<BOMItemDetail> BOMItemDetails { get; set; }
        public virtual DbSet<Material> Materials { get; set; }
        public virtual DbSet<Meeting> Meetings { get; set; }
        public virtual DbSet<DetailMeeting> DetailMeetings { get; set; }
        public virtual DbSet<MeetingRoom> MeetingRooms { get; set; }
        public virtual DbSet<FixRequest> FixRequests { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<DetailPTB> DetailPTBs { get; set; }
        public virtual DbSet<ProposalToBuy> ProposalToBuys { get; set; }
        public virtual DbSet<ProposalRecruitment> ProposalRecruitments { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<WorkPlan> WorkPlans { get; set; }
        public virtual DbSet<WorkGroup> WorkGroups { get; set; }
        public virtual DbSet<OverTime> OverTimes { get; set; }
        public virtual DbSet<DetailOT> DetailOTs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProposalToBuy>()
                .Property(e => e.CreateBy)
                .IsUnicode(false);

            modelBuilder.Entity<User>()
                .Property(e => e.Username)
                .IsUnicode(false);

            modelBuilder.Entity<User>()
                .Property(e => e.Password)
                .IsUnicode(false);
        }
    }
}
