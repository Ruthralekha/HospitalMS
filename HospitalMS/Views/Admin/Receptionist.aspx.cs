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
    public partial class Receptionist : System.Web.UI.Page
    {
        string cs;
        SqlConnection con;

        public void Page_Load(object sender, EventArgs e)
        {
            string cs = System.Configuration.ConfigurationManager.ConnectionStrings["HSP"].ConnectionString;
            SqlConnection con = new SqlConnection(cs);
            if (!IsPostBack)
            {
                ShowReceptionist();
            }
        }
        //Load Receptionists
        private void ShowReceptionist()
        {
            try
            {
                string cs = System.Configuration.ConfigurationManager.ConnectionStrings["HSP"].ConnectionString;
                SqlConnection con = new SqlConnection(cs);
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_GetReceptionists", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                ReceptionistGV.DataSource = dt;
                ReceptionistGV.DataBind();

                con.Close();
            }
            catch (Exception ex)
            {
                ErrMsg.InnerText = ex.Message;
            }


        }
        //Add Receptionist
        protected void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string cs = System.Configuration.ConfigurationManager.ConnectionStrings["HSP"].ConnectionString;
                SqlConnection con = new SqlConnection(cs);
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_AddReceptionist", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RName", RecNameTb.Value);
                cmd.Parameters.AddWithValue("@REmail", RecEmailTb.Value);
                cmd.Parameters.AddWithValue("@RAdd", AddressTb.Value);
                cmd.Parameters.AddWithValue("@RPhone", PhoneTb.Value);
                cmd.Parameters.AddWithValue("@Password", PasswordTb.Value);

                
                cmd.ExecuteNonQuery();
               

                ErrMsg.InnerText = "Receptionist Added!";
                ClearFields();
                ShowReceptionist();

                con.Close();

            }
            catch (Exception ex)
            {
                ErrMsg.InnerText = ex.Message;
            }
        }

        private void ClearFields()
        {
            RecNameTb.Value = "";
            RecEmailTb.Value = "";
            AddressTb.Value = "";
            PhoneTb.Value = "";
            PasswordTb.Value = "";
        }

        int Key = 0;
        protected void ReceptionistGV_SelectedIndexChanged(object sender, EventArgs e)
        {
            RecNameTb.Value = ReceptionistGV.SelectedRow.Cells[2].Text;
            RecEmailTb.Value = ReceptionistGV.SelectedRow.Cells[3].Text;
            AddressTb.Value = ReceptionistGV.SelectedRow.Cells[4].Text;
            PhoneTb.Value = ReceptionistGV.SelectedRow.Cells[5].Text;
            PasswordTb.Value = ReceptionistGV.SelectedRow.Cells[6].Text;

            if (RecNameTb.Value == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(ReceptionistGV.SelectedRow.Cells[1].Text);
            }
        }

        protected void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (RecNameTb.Value == "")
                {
                    ErrMsg.InnerText = "Select a Receptionist!!!";
                }
                else
                {
                    SqlCommand cmd = new SqlCommand("sp_DeleteReceptionist", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RecId", Key);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    ShowReceptionist();
                    ErrMsg.InnerText = "Receptionist Deleted!";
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
            

                    SqlCommand cmd = new SqlCommand("sp_UpdateReceptionist", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RName", RecNameTb.Value);
                    cmd.Parameters.AddWithValue("@REmail", RecEmailTb.Value);
                    cmd.Parameters.AddWithValue("@RAdd", AddressTb.Value);
                    cmd.Parameters.AddWithValue("@RPhone", PhoneTb.Value);
                    cmd.Parameters.AddWithValue("@Password", PasswordTb.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    ShowReceptionist();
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