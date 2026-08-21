using System;
using System.Data;
using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;
// using CharacterGUI.History.DictManager;

namespace CharacterGUI
{
    public class CharacterSheet
    {
        static int gVerbosity = 2;
        int logNumber;
        string filename;

        DictManager dictManager;
        Dictionary<string, int> statBlock;
        Dictionary<string, bool> conditionBlock;

        List<(string, string, string)> mainList;
        List<(string, string, string)> manoList;
        List<(string, string, string)> moveList;
        List<(string, string, string)> invList;

        List<(string, string, string)> triggerOnDamage;
        List<(string, string, string)> triggerOnAction;
        List<(string, string, string)> triggerOnMove;
        List<(string, string, string)> triggerOnMisc;

        string nl = System.Environment.NewLine; //newline
        string dl = "\t"; // delimiter

        CharacterSheet(string pFilename = "characterSheetTemplate.csv")
        {
            filename = pFilename;
            logNumber = 0;
            LogOutput(gVerbosity, 0, "Initialising " + filename);

            statBlock = new Dictionary<string, int>
            {
                {"Victories", 0},
                {"XP", 0}, 
                {"Stamina", 0}, 
                {"MaxStamina", 0}, 
                {"TempStamina", 0}, 
                {"Recoveries", 0}, 
                {"HResource", 0}, 
                {"Surges", 0}, 
                {"Speed", 0}, 
                {"Stability", 0}, 
                {"Renoun", 0}, 
                {"Wealth", 0}, 

                {"Might", 0}, 
                {"Agility", 0}, 
                {"Intuition", 0}, 
                {"Reason", 0}, 
                {"Presence", 0} 
            };
            conditionBlock = new Dictionary<string, bool>
            {
                {"bleeding", false}, 
                {"slowed", false}, 
                {"dazed", false} ,
                {"frightened", false},  
                {"weakened", false}, 
                {"grabbed", false}, 
                {"restrained", false}, 
                {"taunted", false}, 
            };

            mainList = new List<(string, string, string)>();
            manoList = new List<(string, string, string)>();
            moveList = new List<(string, string, string)>();
            invList = new List<(string, string, string)>();

            triggerOnDamage = new List<(string, string, string)>();
            triggerOnAction = new List<(string, string, string)>();
            triggerOnMove = new List<(string, string, string)>();
            triggerOnMisc = new List<(string, string, string)>();

            dictManager = new DictManager();
            
            // import filename
            if (File.Exists("CharacterGUI/Resources/"+filename))
            {
                LogOutput(gVerbosity, 0, "File exists");
                foreach (var line in File.ReadLines("CharacterGUI/Resources/"+filename))
                {
                    AddProperty(line);
                }
            }
            LogOutput(gVerbosity, 1, "Initialised file");
        }


        //==========================================================
        public void AddProperty(string pString)
        {
            string[] substr = pString.Split(dl);
            switch (substr[0])
                    {
                        case "stat": AddStat(substr); break; // category, name, val
                        case "cond": AddCond(substr); break; // category, name, val
                        case "main": AddMain(substr); break; // category, name, desc, tags
                        case "mano": AddMano(substr); break; // category, name, desc, tags
                        case "move": AddMov(substr); break; // category, name, desc, tags
                        case "inventory": AddInventory(substr); break; // category, name, desc
                        case "trig": AddTrigger(substr); break;// category, name, desc, tags
                    }
        }
        void AddStat(string[] substr) // category, name, val
        {
            if (statBlock.ContainsKey(substr[1]))
            {
                statBlock[substr[1]] =  Convert.ToInt32(substr[2]);
            }
        }
        void AddCond(string[] substr) // category, name, bool
        {
            if (statBlock.ContainsKey(substr[1]))
            {
                conditionBlock[substr[1]] =  Convert.ToBoolean(substr[2]);
            }
        }
        void AddMain(string[] substr) // category, name, desc, tags
        {
            mainList.Add((substr[1], substr[2], substr[3]));
        }
        void AddMano(string[] substr) // category, name, desc, tags
        {
            manoList.Add((substr[1], substr[2], substr[3]));
        }
        void AddMov(string[] substr) // category, name, desc, tags
        {
            moveList.Add((substr[1], substr[2], substr[3]));
        }
        void AddInventory(string[] substr) // category, name, desc, tags
        {
            invList.Add((substr[1], substr[2], substr[3]));
        }
        void AddTrigger(string[] substr) // category, name, desc, tags
        {
            switch (substr[1])
            {
                case "OnDamage":
                    triggerOnDamage.Add((substr[1], substr[2], substr[3])); // name, desc, tag
                    break;
                case "OnAction":
                    triggerOnAction.Add((substr[1], substr[2], substr[3])); // name, desc, tag
                    break;
                case "OnMove":
                    triggerOnMove.Add((substr[1], substr[2], substr[3])); // name, desc, tag
                    break;
                case "Misc":
                    triggerOnMisc.Add((substr[1], substr[2], substr[3])); // name, desc, tag
                    break;
            }
        }


        //==========================================================
        void UseAbility()
        {
            // determine ability type
            // get triggers
            // get conditions
            // get HR cost
            // get edges / banes
            // manage surges and hero tokens

        }
        void TakeDamage(int dmgVal)
        {
            // check damage triggers
            int tempStaminaOverflow = statBlock["tempStamina"] - dmgVal;
            if (tempStaminaOverflow > 0)
            {
                statBlock["tempStamina"] = tempStaminaOverflow;
            }
            else
            {
                statBlock["tempStamina"] = 0;
                statBlock["Stamina"] = statBlock["Stamina"] + tempStaminaOverflow;
            }
        }
        void Recover()
        {
            if (statBlock["Recoveries"] > 0)
            {
                statBlock["Recoveries"] = -1;
                statBlock["Stamina"] = statBlock["Stamina"] + statBlock["MaxStamina"] / 3;
                if (statBlock["Stamina"] > statBlock["MaxStamina"])
                {
                    statBlock["Stamina"] = statBlock["MaxStamina"];
                }
            }
            else
            {
                // send warning to gui
            }
        }


        //==========================================================
        public void StartCombat()
        {
            LogOutput(gVerbosity, 0, "Starting combat");
            statBlock["HResource"] = statBlock["Victories"];
            // set once per combat triggers to active
        }
        void StartCombatRound()
        {
            LogOutput(gVerbosity, 0, "Starting round");
            statBlock["HResource"] += 2;
            // set once per round triggers to active
            // reset round action trackers
        }
        void Respite()
        {
            LogOutput(gVerbosity, 0, "Starting respite");
            statBlock["Recoveries"] = statBlock["MaxRecoveries"];
            statBlock["Stamina"] = statBlock["MaxStamina"];
            statBlock["Victories"] = 0;
            
        }


        //==========================================================
        void OpenNewFile()
        {
            SaveChanges();
        }
        void Quit()
        {
            SaveChanges();
        }
        void RevertChanges()
        {
            if (File.Exists("Resources/"+filename+".bak"))
            {
                LogOutput(gVerbosity, 0, "Backup exists");
                string[] backup = File.ReadAllLines("Resources/"+filename);
                File.WriteAllLines("Resources/"+filename, backup);
            }
            else
            {
                LogOutput(gVerbosity, 0, "Backup does not exist");
            }

            LogOutput(gVerbosity, 0, "Ending revert");
        }
        public void SaveChanges()
        {
            LogOutput(gVerbosity, 0, "Stashing changes");
            List<string> stashWrite = new List<string> {};
            List<string> backup;

            LogOutput(gVerbosity, 2, "Stashing stats");
            foreach (var (key, val) in statBlock)
            {
                stashWrite.Add("stat" + dl + key + dl + val.ToString() + dl + ".");
            }
            LogOutput(gVerbosity, 2, "Stashing conditions");
            foreach (var (key, val) in conditionBlock)
            {
                stashWrite.Add("cond" + dl + key + dl + val.ToString() + dl + "." );
            }
            LogOutput(gVerbosity, 2, "Stashing mains");
            foreach (var item in mainList)
            {
                stashWrite.Add("main" + dl + item.Item1 + dl + item.Item2 + dl + item.Item3 );
            }
            LogOutput(gVerbosity, 2, "Stashing manos");
            foreach (var item in manoList)
            {
                stashWrite.Add("mano" + dl + item.Item1 + dl + item.Item2 + dl + item.Item3);
            }
            LogOutput(gVerbosity, 2, "Stashing movements");
            foreach (var item in moveList)
            {
                stashWrite.Add("move" + dl + item.Item1 + dl + item.Item2 + dl + item.Item3);
            }
            LogOutput(gVerbosity, 2, "Stashing inventory");
            foreach (var item in invList)
            {
                stashWrite.Add("inventory" + dl + item.Item1 + dl + item.Item2 + dl + item.Item3);
            }
            LogOutput(gVerbosity, 2, "Stashing trigger on damage");
            foreach (var item in triggerOnDamage)
            {
                stashWrite.Add("trig" + dl + item.Item1 + dl + item.Item2 + dl + item.Item3);
            }
            LogOutput(gVerbosity, 2, "Stashing trigger on action");
            foreach (var item in triggerOnAction)
            {
                stashWrite.Add("trig" + dl + item.Item1 + dl + item.Item2 + dl + item.Item3);
            }
            LogOutput(gVerbosity, 2, "Stashing trigger on move");
            foreach (var item in triggerOnMove)
            {
                stashWrite.Add("trig" + dl + item.Item1 + dl + item.Item2 + dl + item.Item3);
            }
            LogOutput(gVerbosity, 2, "Stashing trigger on misc");
            foreach (var item in triggerOnMisc)
            {
                stashWrite.Add("trig" + dl + item.Item1 + dl + item.Item2 + dl + item.Item3);
            }

            LogOutput(gVerbosity, 1, nl + nl + string.Join(nl,stashWrite.ToArray()) + nl);

            if (File.Exists("CharacterGUI/Resources/"+filename))
            {
                backup = new List<string>(File.ReadAllLines("CharacterGUI/Resources/"+filename));
            }
            else
            {
                backup = stashWrite;
            }

            File.WriteAllLines("CharacterGUI/Resources/"+filename+".bak", backup.ToArray());
            File.WriteAllLines("CharacterGUI/Resources/"+filename, stashWrite.ToArray());

            LogOutput(gVerbosity, 0, "Stashed changes");
        }

        public void LogOutput(int globalVerbosity, int logVerbosity, string outputLine)
        {
            if (globalVerbosity >= logVerbosity)
            {
                Console.WriteLine(logNumber.ToString() + "\t" + outputLine);
                logNumber += 1;
            }
            var bb= new DictManager();
        }

        public static void Main()
        {
            var aa = new CharacterSheet();
            aa.StartCombat();
            aa.AddProperty("mano\tdummyname\tdummytext\tdummytag");
            aa.SaveChanges();

        }

    }
}