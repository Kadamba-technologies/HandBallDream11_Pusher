using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandBallDream11_Pusher
{
    class MatchSummary
    {
    }
        public class TeamStats
        {
        public string TeamA { get; set; }
        public string TeamB { get; set; }
        public string TeamAscore { get; set; }
        public string TeamBscore { get; set; }
        public string MatchResult { get; set; }  
        public string Statusid { get; set; } 
        public string TeamA_First_half { get; set; } 
        public string TeamA_Second_half { get; set; } 
        public string TeamA_Overtime { get; set; } 
        public string TeamA_shoot_out { get; set; }
        public string TeamA_Check { get; set; }
        public string TeamB_First_half { get; set; }
        public string TeamB_Second_half { get; set; }
        public string TeamB_Overtime { get; set; }
        public string TeamB_shoot_out { get; set; }
        public string TeamB_Check { get; set; }

        public List<PlayerObj> PlayerObj = new List<PlayerObj>();
    }
    public class PlayerObj
    {
        public string TeamName { get; set; }
        public string TeamID { get; set; }
        public string JersyNo { get; set; }
        public string PlayerName { get; set; }
        public string Playerid { get; set; }
        public string CompID { get; set; }
        public string MatchID { get; set; }
        public string Goal { get; set; }
        public string Assist { get; set; }  
        public string Save { get; set; }
        public string Penalty_Saved { get; set; }  
        public string Yellow_Card { get; set; }
        public string Ejections { get; set; }
        public string RedCard_BlueCard { get; set; }
        public string Penalty_Miss { get; set; }
        public string substitute { get; set; }
        public string starter { get; set; }
        public string Position { get; set; }
        public string Position_D11 { get; set; }  
    }
}
