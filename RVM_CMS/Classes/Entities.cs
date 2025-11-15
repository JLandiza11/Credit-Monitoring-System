using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RVM_CMS
{
   
        public class Entities
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public DateTime CreatedAt { get; set; }
        }
        
        public class Person:Entities
        {
            public string SchoolID      { get; set; }
            public string GeneratedID   { get; set; }
            public string FName         { get; set; }
            public string MName         { get; set; }
            public string LName         { get; set; }
            public string d_ID          { get; set; }
            public string Department    { get; set; }
            public string Contact       { get; set; }
        }

        public class Item : Entities
        {
            public int iID                  { get; set; }
            public string c_ID              { get; set; }
            public string Category          { get; set; }
            public int Stocks               { get; set; }
            public double Price             { get; set; }
            public DateTime Purchased_At    { get; set; }
            public string ImgPath           { get; set; }
            public string Description       { get; set; }
            private string oldDeptName      { get; set; }

        }

        public class User : Entities
        {
            public string Username      { get; set; }
            public string FName         { get; set; }
            public string MName         { get; set; }
            public string LName         { get; set; }
            public string Password      { get; set; }
            public string r_ID          { get; set; }
            public string Role          { get; set; }
            public string Contact       { get; set; }
            public string FullName
            {
                get
                {
                    return (FName + " " + MName + " " + LName).Replace("  ", " ").Trim();
                }
            }
        }

        public class Transation : Entities
        {
            public string p_ID          { get; set; }
            public string i_ID          { get; set; }
            public int Quantity         { get; set; }
            public int Amount           { get; set; }
        }

        public class ReportRow
        {
            public int No { get; set; }
            public string TransactionID { get; set; }
            public string PersonnelID { get; set; }
            public string Fullname { get; set; }
            public string ItemName { get; set; }
            public decimal Total { get; set; }
            public decimal Qty { get; set; }
            public decimal TotalPerItem { get; set; }
        }

        public class Category
        {
            public string ID            { get; set; }
            public string Name          { get; set; }
        }

        public class role
        {
            public string ID { get; set; }
            public string Name { get; set; }
        }
        public class Dept
        {
            public string ID { get; set; }
            public string Name { get; set; }
            public override string ToString()
            {
                return Name; // ensures cmb_Department shows the correct text
            }
        }

        public class FinalReportLog
        {
            public string TransactionIDs { get; set; }
            public string PersonnelName { get; set; }
            public decimal CreditedAmount { get; set; }
        }
    
        
}

