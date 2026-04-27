namespace Model.ERP
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class DataAccessERP : DbContext
    {
        public DataAccessERP()
            : base("name=DataAccessERP")
        {
        }
        //public virtual DbSet<Z_POReceipt> eZ_POReceipt { get; set; }
        //public virtual DbSet<Z_JobByDay> eZ_JobByDay { get; set; }
        //public virtual DbSet<location_mst> e_location_mst { get; set; }
        //public virtual DbSet<Z_RealTimeInventory> eZ_RealTimeInventory { get; set; }
        //public virtual DbSet<ConnectionInformation> e_ConnectionInformation { get; set; }
        //public virtual DbSet<user_local_mst> e_user_local_mst { get; set; }
        //public virtual DbSet<UserNames> e_UserNames { get; set; }
        //public virtual DbSet<custaddr_mst> e_custaddr_mst { get; set; }
        //public virtual DbSet<po_mst> e_po_mst { get; set; }
        //public virtual DbSet<grn_hdr_mst> e_grn_hdr_mst { get; set; }
        //public virtual DbSet<jrt_sch_mst> e_jrt_sch_mst { get; set; }
        //public virtual DbSet<whse_mst> e_whse_mst { get; set; }
        //public virtual DbSet<matltran_mst> e_matltran_mst { get; set; }
        //public virtual DbSet<grn_line_mst> e_grn_line_mst { get; set; }
        //public virtual DbSet<poitem_mst> e_poitem_mst { get; set; }
        public virtual DbSet<job_sch_mst> e_job_sch_mst { get; set; }
        //public virtual DbSet<vendor_mst> e_vendor_mst { get; set; }
        //public virtual DbSet<vendaddr_mst> e_vendaddr_mst { get; set; }
        public virtual DbSet<item_mst> e_item_mst { get; set; }
        //public virtual DbSet<projtask_mst> e_projtask_mst { get; set; }
        //public virtual DbSet<projmatl_mst> e_projmatl_mst { get; set; }
        //public virtual DbSet<proj_mst> e_proj_mst { get; set; }
        //public virtual DbSet<u_m_conv_mst> e_u_m_conv_mst { get; set; }
        public virtual DbSet<wc_mst> e_wc_mst { get; set; }
        //public virtual DbSet<RGRP000_mst> e_RGRP000_mst { get; set; }
        public virtual DbSet<jobroute_mst> e_jobroute_mst { get; set; }
        public virtual DbSet<jobmatl_mst> e_jobmatl_mst { get; set; }
        public virtual DbSet<job_mst> e_job_mst { get; set; }
        //public virtual DbSet<ORDER000_mst> e_ORDER000_mst { get; set; }
        //public virtual DbSet<ORDIND000_mst> e_ORDIND000_mst { get; set; }
        //public virtual DbSet<JOB000_mst> e_JOB000_mst { get; set; }
        //public virtual DbSet<RESSCHD000_mst> e_RESSCHD000_mst { get; set; }
        //public virtual DbSet<vendaddr_mst> vendaddr_msts { get; set; }
        //public virtual DbSet<vendor_mst> vendor_msts { get; set; }
        //public virtual DbSet<item_mst> item_msts { get; set; }
        //public virtual DbSet<bank_hdr_mst> e_bank_hdr_mst { get; set; }
        //public virtual DbSet<country_mst> e_country_mst { get; set; }
        //public virtual DbSet<currency_mst> e_currency_mst { get; set; }
        //public virtual DbSet<vendcat_mst> e_vendcat_mst { get; set; }
        //public virtual DbSet<terms_mst> e_terms_mst { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

        }
    }
}
