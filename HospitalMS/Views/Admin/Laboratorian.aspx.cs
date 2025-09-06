using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace HospitalMS.Views.Admin
{
    public partial class Laboratorian : System.Web.UI.Page
    {
        string cs;
        SqlConnection con;
        protected void Page_Load(object sender, EventArgs e)
        {
            string cs = System.Configuration.ConfigurationManager.ConnectionStrings["HSP"].ConnectionString;
            SqlConnection con = new SqlConnection(cs);
            if (!IsPostBack)
            {
                ShowLaboratorian();
            }
            
        }
        private void ShowLaboratorian()
        {
            try
            {
                string cs = System.Configuration.ConfigurationManager.ConnectionStrings["HSP"].ConnectionString;
                SqlConnection con = new SqlConnection(cs);
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_GetLaboratorian", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                LaboratorianGv.DataSource = dt;
                LaboratorianGv.DataBind();

                con.Close();
            }
            catch (Exception ex)
            {
                ErrMsg.InnerText = ex.Message;
            }
           
        }
        //Add this overriden method
        public override void VerifyRenderingInServerForm(Control control)
        {

        }

        protected void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string cs = System.Configuration.ConfigurationManager.ConnectionStrings["HSP"].ConnectionString;
                SqlConnection con = new SqlConnection(cs);
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_AddLaboratorian", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@LabName", LabNameTb.Value);
                cmd.Parameters.AddWithValue("@LabEmail", EmailTb.Value);
                cmd.Parameters.AddWithValue("@LabPass", PasswordTb.Value);
                cmd.Parameters.AddWithValue("@LabPhone", PhoneTb.Value);
                cmd.Parameters.AddWithValue("@LabAddress",AddressTb.Value);
                cmd.Parameters.AddWithValue("@LabGen", GenderTb.SelectedValue);
                
                cmd.ExecuteNonQuery();
               

                ErrMsg.InnerText = " Laboratorian Added!";
                ClearFields();
                ShowLaboratorian();

                con.Close();
            }
            catch (Exception ex)
            {
                ErrMsg.InnerText = ex.Message;
            }
        }

        private void ClearFields()
        {
            LabNameTb.Value = "";
            EmailTb.Value = "";
            PasswordTb.Value = "";
            PhoneTb.Value = "";
            AddressTb.Value = "";
            GenderTb.SelectedIndex = -1;
            
        }

        int Key = 0;
        protected void LaboratorianGv_SelectedIndexChanged(object sender, EventArgs e)
        {
            LabNameTb.Value = LaboratorianGv.SelectedRow.Cells[2].Text;
            EmailTb.Value = LaboratorianGv.SelectedRow.Cells[3].Text;
            PasswordTb.Value = LaboratorianGv.SelectedRow.Cells[4].Text;
            PhoneTb.Value = LaboratorianGv.SelectedRow.Cells[5].Text;
            
            AddressTb.Value = LaboratorianGv.SelectedRow.Cells[6].Text;
            GenderTb.SelectedItem.Value = LaboratorianGv.SelectedRow.Cells[7].Text;

            if (LabNameTb.Value == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(LaboratorianGv.SelectedRow.Cells[1].Text);
            }
        }

        protected void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {

                if (LabNameTb.Value == "")
                {
                    ErrMsg.InnerText = "Select a Laboratorian!!!";
                }
                else
                {


                    SqlCommand cmd = new SqlCommand("sp_DeleteLaboratorian", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@LabId", Key);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    ShowLaboratorian();
                    ErrMsg.InnerText = "Laboratorian Deleted!";
                    ClearFields();

                }
            }
            catch (Exception ex)
            {
                ErrMsg.InnerText = ex.Message;
            }
        }

        protected void EditBtn_Click(object sender, EventArgs e)
        {
           
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_UpdateLaboratorian", con);
                   cmd.CommandType = CommandType.StoredProcedure;

                  cmd.Parameters.AddWithValue("@LabName", LabNameTb.Value);
                  cmd.Parameters.AddWithValue("@LabEmail", EmailTb.Value);
                  cmd.Parameters.AddWithValue("@LabPass", PasswordTb.Value);
                  cmd.Parameters.AddWithValue("@LabPhone", PhoneTb.Value);
                  cmd.Parameters.AddWithValue("@LabAddress", AddressTb.Value);
                  cmd.Parameters.AddWithValue("@LabGen", GenderTb.SelectedValue);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    ShowLaboratorian();
                    ErrMsg.InnerText = "Receptionist Updated!";
                    ClearFields();

                }
                catch (Exception ex)
                {
                    ErrMsg.InnerText = ex.Message;
                }
           
        }
    }
}