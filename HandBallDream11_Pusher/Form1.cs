using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace HandBallDream11_Pusher
{
    public partial class Form1 : Form
    {

        MasterDAL HandBall = new MasterDAL("HandBall");
        string FolderPath;
        public Form1()
        {
            InitializeComponent();
            timer1 = new Timer();
            timer1.Interval = 30000; // here time in milliseconds
            timer1.Tick += timer1_Tick;
        }
        void timer1_Tick(object sender, System.EventArgs e)
        {

            UploadJson();

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                bindData();
            }
            catch { }
        }

        private void bindData()
        {
            comboBox1.DataSource = HandBall.GetDataTable("select id as ID , Competition_name as Name from Competition  order by id desc");
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "ID";
            comboBox1.SelectedIndex = -1;
        }
        void UploadJson()
        {
            try
            {
                var MatchID = (comboBox2.SelectedValue).ToString().Split('/')[0];
                var compid = comboBox1.SelectedValue; 
                HandBallDream11pusher(MatchID , compid);
            }
            catch
            {
                listBox2.Items.Add("UploadJson_Error");
            }
        }

        private void HandBallDream11pusher(string matchID, object compid)
        {
            var ds = new DataSet();
            var matchempty = new DataTable(); 
            try
            {

                ds = HandBall.GetDataSet("exec D11_Scorecard @compid ="+ compid + ", @Matchid=" + matchID);

                TeamStats TeamStats = new TeamStats();
                TeamStats.TeamA = Convert.ToString(ds.Tables["Table"].Rows[0]["TeamA"]);
                TeamStats.TeamB = Convert.ToString(ds.Tables["Table"].Rows[0]["TeamB"]);
                TeamStats.TeamAscore = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamAScore"]);
                TeamStats.TeamBscore = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamBScore"]);
                TeamStats.Statusid = Convert.ToString(ds.Tables["Table3"].Rows[0]["Statusid"]);
                TeamStats.MatchResult = Convert.ToString(ds.Tables["Table3"].Rows[0]["Result"]);
                TeamStats.TeamA_First_half = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamA_First_half"]);
                TeamStats.TeamA_Second_half = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamA_Second_half"]);
                TeamStats.TeamA_Overtime = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamA_Overtime"]);
                TeamStats.TeamA_shoot_out = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamA_shoot_out"]);
                TeamStats.TeamA_Check = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamA_Check"]);
                TeamStats.TeamB_First_half = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamB_First_half"]);
                TeamStats.TeamB_Second_half = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamB_Second_half"]);
                TeamStats.TeamB_Overtime = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamB_Overtime"]);
                TeamStats.TeamB_shoot_out = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamB_shoot_out"]);
                TeamStats.TeamB_Check = Convert.ToString(ds.Tables["Table3"].Rows[0]["TeamB_Check"]);

                foreach (DataRow dr in ds.Tables["Table1"].Rows)
                {

                    PlayerObj TAP = new PlayerObj();
                    TAP.TeamName = dr["TeamName"].ToString();
                    TAP.TeamID = dr["TeamID"].ToString();
                    TAP.PlayerName = dr["PlayerName"].ToString(); 
                    TAP.Playerid = dr["Playerid"].ToString(); 
                    TAP.CompID = dr["CompID"].ToString(); 
                    TAP.MatchID = dr["MatchID"].ToString(); 
                    TAP.Goal = dr["Goal"].ToString(); 
                    TAP.Assist = dr["Assist"].ToString(); 
                    TAP.Save = dr["Save"].ToString(); 
                    TAP.Penalty_Saved = dr["Penalty_Saved"].ToString(); 
                    TAP.Yellow_Card = dr["Yellow_Card"].ToString(); 
                    TAP.Ejections = dr["Ejections"].ToString(); 
                    TAP.RedCard_BlueCard = dr["RedCard_BlueCard"].ToString(); 
                    TAP.Penalty_Miss = dr["Penalty_Miss"].ToString(); 
                    TAP.substitute = dr["IsSub"].ToString(); 
                    TAP.starter = dr["IsStarted"].ToString(); 
                    TAP.Position = dr["Position"].ToString(); 
                    TAP.Position_D11 = dr["D11_Position"].ToString(); 
                     
                    TeamStats.PlayerObj.Add(TAP);
                }

                foreach (DataRow dr in ds.Tables["Table2"].Rows)
                {

                    PlayerObj TBP = new PlayerObj();
                    TBP.TeamName = dr["TeamName"].ToString();
                    TBP.TeamID = dr["TeamID"].ToString();
                    TBP.PlayerName = dr["PlayerName"].ToString();
                    TBP.Playerid = dr["Playerid"].ToString();
                    TBP.CompID = dr["CompID"].ToString();
                    TBP.MatchID = dr["MatchID"].ToString();
                    TBP.Goal = dr["Goal"].ToString();
                    TBP.Assist = dr["Assist"].ToString();
                    TBP.Save = dr["Save"].ToString();
                    TBP.Penalty_Saved = dr["Penalty_Saved"].ToString();
                    TBP.Yellow_Card = dr["Yellow_Card"].ToString();
                    TBP.Ejections = dr["Ejections"].ToString();
                    TBP.RedCard_BlueCard = dr["RedCard_BlueCard"].ToString();
                    TBP.Penalty_Miss = dr["Penalty_Miss"].ToString();
                    TBP.substitute = dr["IsSub"].ToString();
                    TBP.starter = dr["IsStarted"].ToString();
                    TBP.Position = dr["Position"].ToString();
                    TBP.Position_D11 = dr["D11_Position"].ToString();

                    TeamStats.PlayerObj.Add(TBP);

                }

                var serializer = new JavaScriptSerializer();
                serializer.MaxJsonLength = 2147483644;

                var Json = serializer.Serialize(TeamStats);

                if (!Directory.Exists(textBox1.Text.Trim() + "\\" + matchID))
                {
                    System.IO.Directory.CreateDirectory(textBox1.Text.Trim() + "\\" + matchID);
                }
                string Filename = "Dream11_Pusher.json";
                string FullPath = FolderPath + "\\" + matchID + "\\" + "Dream11_Pusher.json";
                System.IO.File.WriteAllText(textBox1.Text.Trim() + "\\" + matchID + "\\" + ""+matchID+".json", Json);

                PushJson_New(Convert.ToInt32(matchID));

                //listBox1.Items.Add("Dream11_Pusher");
            }
            catch (Exception ex)
            {
                listBox2.Items.Add("Pusher_Error");
            }
        }
        private void PushJson_New(int formatId)
        {
            try
            {
                listBox1.Invoke(new MethodInvoker(
                      delegate
                      {
                          listBox1.Items.Add("[Pushing JSON Time: " + DateTime.Now.ToString() + "] For Matchid " + formatId + " ");
                          int itemsPerPage = (int)(listBox1.Height / listBox1.ItemHeight) + 3;
                          listBox1.TopIndex = listBox1.Items.Count - itemsPerPage;
                          listBox1.SelectedIndex = listBox1.Items.Count - 1;
                      })); 
                using (WebClient client = new WebClient())
                {
                    client.Credentials = new NetworkCredential("ftpadmin", "ftp@123"); 
                    client.UploadFile("ftp://chennai.cricket-21.com//resources/downloads" + formatId + ".json", WebRequestMethods.Ftp.UploadFile, textBox1.Text.Trim() + "\\" + formatId + "\\" + "" + formatId + ".json");

                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error");
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string q = ("select matchid as ID , cast (matchid as varchar)+' - ' +[dbo].[fn_GetMatchName](MatchID) as MatchName from matches where CompetitionId = " + comboBox1.SelectedValue);
                DataTable dt = HandBall.GetDataTable(q);
                comboBox2.DataSource = dt;
                comboBox2.DisplayMember = "MatchName";
                comboBox2.ValueMember = "ID";
                comboBox2.SelectedIndex = -1;

            }
            catch
            {

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            FolderBrowserDialog objBrowser = new FolderBrowserDialog();
            objBrowser.ShowDialog();
            textBox1.Text = objBrowser.SelectedPath.ToString();
            FolderPath = textBox1.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            button3.Enabled = true;
            UploadJson();
            timer1.Start();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            timer1.Stop();
            button2.Enabled = true;
            button3.Enabled = false;
        }
   
    }

}
