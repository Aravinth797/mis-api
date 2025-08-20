using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MisDataApi.Models
{
    [Table("mis_data")] // 👈 must match your Postgres table name
    public class MisData
    {
        [Key]
        public string sr_na { get; set; }
        public string? month { get; set; }
        public string? conduct_person { get; set; }
        public string? budget_type { get; set; }
        public string? budget { get; set; }
        public string? division { get; set; }
        public string? depertement { get; set; }
        public string? location { get; set; }
        public string? type { get; set; }
        public string? product { get; set; }
        public string? amc_renewal { get; set; }
        public string? ticket_na { get; set; }
        public string? ticket_statues { get; set; }
        public string? description { get; set; }
        public string? qny { get; set; }
        public string? status { get; set; }
        public string? quotes { get; set; }
        public string? negotation { get; set; }
        public string? vendor_name { get; set; }
        public string? pr_number { get; set; }
        public string? pr_date { get; set; }
        public string? pr_statues { get; set; }
        public string? oodu_po_na { get; set; }
        public string? oodu_po_date { get; set; }
        public string? oodu_approval_statues { get; set; }
        public string? camppa_approval { get; set; }
        public string? camppa_na { get; set; }
        public string? camppa_approval_date { get; set; }
        public string? powo { get; set; }
        public string? po_wo_date { get; set; }
        public string? order_placed { get; set; }
        public string? material_recevied_date { get; set; }
        public string? invoice_recevied_date { get; set; }
        public string? invoice_number { get; set; }
        public string? invoice_date { get; set; }
        public string? serial_no { get; set; }
        public string? asset_tag { get; set; }
        public string? invoice_submitted_date { get; set; }
        public string? invoice_signed_by_finance_date { get; set; }
        public string? it_nate_sl_na { get; set; }
        public string? invoice_statues { get; set; }
        public string? amount { get; set; }
        public string? payment_statues { get; set; }
        public string? utr_na { get; set; }
        public string? remarks { get; set; }
        public string? admin { get; set; }
        public string? mt_mrr { get; set; }
        public string? mt_transcription { get; set; }
        public string? e_pub { get; set; }
        public string? rta { get; set; }
        public string? bk_rmrs { get; set; }
        public string? bk_kcpc { get; set; }
        public string? bk_ctrs { get; set; }
        public string? bk_ybpl { get; set; }
        public string? bk_staf { get; set; }
        public string? tel_ktn { get; set; }
        public string? tel_kk { get; set; }
        public string? tel_ap { get; set; }
        public string? tel_madhavaram { get; set; }
        public string? tel_cbe { get; set; }
        public string? ftth { get; set; }
        public string? collections { get; set; }
        public string? metropolish_tn { get; set; }
        public string? metropolish_kk { get; set; }
        public string? total { get; set; }
    }
}
