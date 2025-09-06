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
    public partial class Doctor : System.Web.UI.Page
    {
        string cs;
        SqlConnection con;
        protected void Page_Load(object sender, EventArgs e)
        {
            string cs = System.Configuration.ConfigurationManager.ConnectionStrings["HSP"].ConnectionString;
            SqlConnection con = new SqlConnection(cs);
            if (!IsPostBack)
            {
                ShowDoctors();
            }
        }
        private void ShowDoctors()
        {
            try
            {
                string cs = System.Configuration.ConfigurationManager.ConnectionStrings["HSP"].ConnectionString;
                SqlConnection con = new SqlConnection(cs);
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_GetDoctors", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                DoctorsGv.DataSource = dt;
                DoctorsGv.DataBind();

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
              
                SqlCommand cmd = new SqlCommand("sp_AddDoctors", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DocName", DocNameTb.Value);
                cmd.Parameters.AddWithValue("@DocPhone", DocPhoneTb.Value);
                cmd.Parameters.AddWithValue("@DocExp", DocExpTb.Value);
                cmd.Parameters.AddWithValue("@DocSpec", SpecialisationTb.Value);
                cmd.Parameters.AddWithValue("@DocGen ", GenderTb.SelectedValue);
                cmd.Parameters.AddWithValue("@DocAdd", AddressTb.Value);
                cmd.Parameters.AddWithValue("@DocPass", PasswordTb.Value);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                ErrMsg.InnerText = " Doctors Added!";
                ClearFields();
                ShowDoctors();

               
            }
            catch (Exception ex)
            {
                ErrMsg.InnerText = ex.Message;
            }
        }

        private void ClearFields()
        {
            DocNameTb.Value = "";
            DocPhoneTb.Value = "";
            DocExpTb.Value = "";
            SpecialisationTb.Value = "";
            GenderTb.SelectedValue = "";
            AddressTb.Value = "";
            PasswordTb.Value = "";
        }

        int Key = 0;
        protected void DoctorsGv_SelectedIndexChanged(object sender, EventArgs e)
        {
            DocNameTb.Value = DoctorsGv.SelectedRow.Cells[2].Text;
            DocPhoneTb.Value = DoctorsGv.SelectedRow.Cells[3].Text;
            DocExpTb.Value = DoctorsGv.SelectedRow.Cells[4].Text;
            SpecialisationTb.Value = DoctorsGv.SelectedRow.Cells[5].Text;
            GenderTb.SelectedValue = DoctorsGv.SelectedRow.Cells[6].Text;
            AddressTb.Value = DoctorsGv.SelectedRow.Cells[7].Text;
            PasswordTb.Value = DoctorsGv.SelectedRow.Cells[8].Text;

            if (DocNameTb.Value == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(DoctorsGv.SelectedRow.Cells[1].Text);
            }
        }

        protected void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (DocNameTb.Value == "")
                {
                    ErrMsg.InnerText = "Select a Doctor!!!";
                }
                else
                {

                    SqlCommand cmd = new SqlCommand("sp_DeleteDoctors", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DocId", Key);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    ShowDoctors();
                    ErrMsg.InnerText = "Doctors Deleted!";
                    ClearFields();
                }

            }
            catch (Exception Ex)
            {
                ErrMsg.InnerText = Ex.Message;
            }
        }

        protected void EditBtn_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateReceptionist", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DocName", DocNameTb.Value);
                cmd.Parameters.AddWithValue("@DocPhone", DocPhoneTb.Value);
                cmd.Parameters.AddWithValue("@DocExp", DocExpTb.Value);
                cmd.Parameters.AddWithValue("@DocSpec", SpecialisationTb.Value);
                cmd.Parameters.AddWithValue("@DocGen ", GenderTb.SelectedValue);
                cmd.Parameters.AddWithValue("@DocAdd", AddressTb.Value);
                cmd.Parameters.AddWithValue("@DocPass", PasswordTb.Value);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                ShowDoctors();
                ErrMsg.InnerText = "Doctors Updated!";
                ClearFields();
            }
            catch (Exception Ex)
            {
                ErrMsg.InnerText = Ex.Message;
            }
        }
    }
    
}