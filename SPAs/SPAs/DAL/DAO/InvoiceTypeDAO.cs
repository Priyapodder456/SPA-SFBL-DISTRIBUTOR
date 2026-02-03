using SPAs.DAL.Gateway;
using SPAs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace SPAs.DAL.DAO
{
    public class InvoiceTypeDAO
    {
        IDGenerated idGenerated = new IDGenerated();
        DBConnection dbCon = new DBConnection();
        DBHelper dbHelper = new DBHelper();

        public string maxID { get; set; }

        public List<InvoiceTypeModel> GetDataList(string TypeCode)
        {
            string Qry = "";
            Qry = "Select TYPE_CODE, TYPE_NAME, REMARKS From INVOICE_TYPE ";
            if (TypeCode != "" && TypeCode != null)
            {
                Qry = Qry + "WHERE UPPER(TYPE_NAME) LIKE UPPER('" + TypeCode + "%')";
            }

            Qry = Qry + "ORDER BY TYPE_CODE";

            DataTable dt = dbHelper.GetDataTable(Qry);
            List<InvoiceTypeModel> item;
            item = (from DataRow row in dt.Rows
                    select new InvoiceTypeModel
                    {
                        TypeCode = row["TYPE_CODE"].ToString(),
                        TypeName = row["TYPE_NAME"].ToString(),
                        Remarks = row["REMARKS"].ToString()
                    }).ToList();

            return item;
        }

        public Int64 Save(InvoiceTypeModel invoiceTypeModel)
        {
            if ((invoiceTypeModel.TypeCode == "") || (invoiceTypeModel.TypeCode == null))
            {
                string getId = idGenerated.getMAXID("SUBSTR(TYPE_CODE,-3,6)", "INVOICE_TYPE", "fm000");
                getId = "INV" + getId;
                invoiceTypeModel.TypeCode = getId;
                maxID = invoiceTypeModel.TypeCode;
                string qry = "INSERT INTO INVOICE_TYPE (TYPE_CODE,TYPE_NAME,REMARKS) VALUES('" + invoiceTypeModel.TypeCode + "', '" + invoiceTypeModel.TypeName + "', '"+invoiceTypeModel.Remarks+"')";
                if (dbHelper.CmdExecute(qry) > 0)
                {
                    return 0;
                }
                else
                {
                    return 1;
                }
            }
            else
            {
                maxID = invoiceTypeModel.TypeCode;
                string qry = "UPDATE INVOICE_TYPE SET TYPE_NAME = '" + invoiceTypeModel.TypeName + "', REMARKS = '" + invoiceTypeModel.Remarks + "' WHERE TYPE_CODE = '" + invoiceTypeModel.TypeCode + "'";
                if (dbHelper.CmdExecute(qry) > 0)
                {
                    return 0;
                }
                else
                {
                    return 1;
                }
            }
        }

        public Int64 DeleteRow(string TypeCode)
        {
            string qry = "DELETE FROM INVOICE_TYPE WHERE TYPE_CODE = '" + TypeCode + "' ";
            if (dbHelper.CmdExecute(qry) > 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }
    }
}