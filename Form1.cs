using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FISH.JPG_PP4_
{
    public partial class forgroundmainmenu : Form
    {
        private Random rand = new Random();
        private bool isFishing = false;
        private bool fishOnHook = false;
        private int reactionTime = 0;
        private int score = 0;
        private int money = 0;

        // Fish model
        private class Fish
        {
            public int Index { get; set; }
            public string Name { get; set; }
            public double Weight { get; set; } // kg
            public int Price { get; set; } // coins when sold

            public override string ToString()
            {
                return $"#{Index} {Name} - {Weight:0.00}kg (Sell: {Price}c)";
            }
        }

        private Fish currentFish = null;
        // pending multipliers and mutation state computed when a fish bites
        private string pendingMutation = "None";
        private double pendingPriceMultiplier = 1.0;
        private double pendingWeightMultiplier = 1.0;
        private int pendingPenalty = 0; // coins to deduct on bad mutations

        // struggle / spam-reel mechanic
        private bool inStruggle = false;
        private int struggleClicksNeeded = 0;
        private int struggleClicksDone = 0;
        private System.Windows.Forms.Timer struggleTimer = null;
        private System.Collections.Generic.List<Fish> fishTypes = new System.Collections.Generic.List<Fish>();
        private bool havePremiumBait = false;
        private int rodLevel = 1;
        private int caughtIndex = 0; // unique index for each fish caught

        public forgroundmainmenu()
        {
            try
            {
                InitializeComponent();
                // create a water background for the PictureWater control
                SetWaterImage();
                InitializeFishTypes();
                UpdateUI();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Initialization error: " + ex.Message + "\n\n" + ex.StackTrace, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeFishTypes()
        {
            // Add a bunch of different fish with index, weight and price
            // Base sell prices intentionally low — mutations will give most of the money
            fishTypes.Add(new Fish { Index = 1, Name = "Bluegill", Weight = 0.2, Price = 2 });
            fishTypes.Add(new Fish { Index = 2, Name = "Trout", Weight = 0.8, Price = 5 });
            fishTypes.Add(new Fish { Index = 3, Name = "Bass", Weight = 1.5, Price = 8 });
            fishTypes.Add(new Fish { Index = 4, Name = "Salmon", Weight = 3.2, Price = 18 });
            fishTypes.Add(new Fish { Index = 5, Name = "Catfish", Weight = 4.0, Price = 15 });
            fishTypes.Add(new Fish { Index = 6, Name = "Pike", Weight = 6.3, Price = 30 });
            fishTypes.Add(new Fish { Index = 7, Name = "Tuna", Weight = 12.5, Price = 90 });
            fishTypes.Add(new Fish { Index = 8, Name = "Marlin", Weight = 80.0, Price = 600 });
            fishTypes.Add(new Fish { Index = 9, Name = "Carp", Weight = 2.2, Price = 10 });
            fishTypes.Add(new Fish { Index = 10, Name = "Goldfish", Weight = 0.05, Price = 1 });
            // Additional common/rare varieties to increase variety
            fishTypes.Add(new Fish { Index = 11, Name = "Perch", Weight = 0.6, Price = 4 });
            fishTypes.Add(new Fish { Index = 12, Name = "Herring", Weight = 0.3, Price = 2 });
            fishTypes.Add(new Fish { Index = 13, Name = "Mullet", Weight = 1.0, Price = 6 });
            fishTypes.Add(new Fish { Index = 14, Name = "Sturgeon", Weight = 15.0, Price = 180 });
            fishTypes.Add(new Fish { Index = 15, Name = "Anchovy", Weight = 0.02, Price = 1 });
        }

        private void btnCast_Click(object sender, EventArgs e)
        {
            if (isFishing)
                return;

            isFishing = true;
            fishOnHook = false;

            lblStatus.Text = "Casting line...";

            reactionTime = rand.Next(2000, 5000);
            // Make bites slightly more frequent overall so there's more to catch
            reactionTime = rand.Next(1000, 3500);
            gameTimer.Interval = reactionTime;
            gameTimer.Start();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            gameTimer.Stop();

            fishOnHook = true;
            // pick a fish based on rarity and upgrades
            currentFish = PickRandomFish();
            // Precompute mutation and multipliers now so money is mostly mutation-driven
            pendingMutation = "None";
            pendingPriceMultiplier = 1.0;
            pendingWeightMultiplier = 1.0;

            int roll = rand.Next(1, 101);
            if (roll <= 3)
            {
                pendingMutation = "Enchanted"; // very rare
                pendingPriceMultiplier = 8.0; // much larger reward
                pendingWeightMultiplier = 1.5;
            }
            else if (roll <= 10)
            {
                pendingMutation = "Golden"; // rare
                pendingPriceMultiplier = 6.0;
                pendingWeightMultiplier = 1.2;
            }
            else if (roll <= 25)
            {
                pendingMutation = "Giant"; // uncommon
                pendingPriceMultiplier = 4.0;
                pendingWeightMultiplier = 1.75;
            }
            else if (roll <= 40)
            {
                pendingMutation = "Rare Pattern"; // uncommon
                pendingPriceMultiplier = 2.5;
            }
            else if (roll <= 55)
            {
                // Bad mutation: diseased fish reduce sale value and cost you coins
                pendingMutation = "Diseased";
                pendingPriceMultiplier = 0.5;
                // penalty scales with fish base price
                pendingPenalty = (int)Math.Ceiling(currentFish.Price * 1.0);
            }
            else if (roll <= 65)
            {
                // Worse bad mutation
                pendingMutation = "Mangled";
                pendingPriceMultiplier = 0.2;
                pendingPenalty = (int)Math.Ceiling(currentFish.Price * 1.5);
            }

            // Decide if this fish will struggle (require spam-reel). Bigger fish more likely.
            bool willStruggle = false;
            if (currentFish.Weight >= 10) willStruggle = rand.NextDouble() < 0.6;
            else if (currentFish.Weight >= 5) willStruggle = rand.NextDouble() < 0.4;
            else if (currentFish.Weight >= 2) willStruggle = rand.NextDouble() < 0.25;
            else willStruggle = rand.NextDouble() < 0.08;

            if (willStruggle)
            {
                inStruggle = true;
                struggleClicksDone = 0;
                // required clicks scale with weight and rod level
                struggleClicksNeeded = 3 + Math.Min(10, (int)Math.Ceiling(currentFish.Weight)) + (rodLevel - 1);

                // create and start struggle timer if not already
                if (struggleTimer == null)
                {
                    struggleTimer = new System.Windows.Forms.Timer();
                    struggleTimer.Tick += struggleTimer_Tick;
                }

                // give a bit more time for multiple clicks
                struggleTimer.Interval = 3000 + (struggleClicksNeeded * 250);
                struggleTimer.Start();

                lblStatus.Text = $"A {currentFish.Name} is fighting! Spam 'Reel'! (0/{struggleClicksNeeded})";
            }
            else
            {
                inStruggle = false;
                // Start escape timer (2 seconds to react)
                escapeTimer.Interval = 2000;
                escapeTimer.Start();
                lblStatus.Text = $"A fish is biting! It's a {currentFish.Name} — reel it in!" + (pendingMutation != "None" ? $" ({pendingMutation})" : "");
            }
        }

        private void struggleTimer_Tick(object sender, EventArgs e)
        {
            // struggle time expired
            if (struggleTimer != null)
                struggleTimer.Stop();

            if (inStruggle && fishOnHook)
            {
                lblStatus.Text = "The fish got away during the struggle!";
                inStruggle = false;
                fishOnHook = false;
                isFishing = false;
                // clear pending mutation/penalty since fish escaped
                pendingMutation = "None";
                pendingPriceMultiplier = 1.0;
                pendingWeightMultiplier = 1.0;
                pendingPenalty = 0;
            }
        }

        private void escapeTimer_Tick(object sender, EventArgs e)
        {
            escapeTimer.Stop();

            if (fishOnHook)
            {
                lblStatus.Text = "The fish got away!";
                fishOnHook = false;
                isFishing = false;
                // clear pending mutation/penalty since fish escaped
                pendingMutation = "None";
                pendingPriceMultiplier = 1.0;
                pendingWeightMultiplier = 1.0;
                pendingPenalty = 0;
            }
        }

        private void btnReel_Click(object sender, EventArgs e)
        {
            // Allow reeling if currently fishing, a fish is on the hook, or we're in a struggle
            if (!isFishing && !fishOnHook && !inStruggle)
            {
                lblStatus.Text = "You need to cast first!";
                return;
            }

            // If player reels while escape timer is running, stop it
            if (escapeTimer.Enabled)
                escapeTimer.Stop();

            if (inStruggle)
            {
                // handle spam-reel clicks even if fishOnHook was toggled
                struggleClicksDone++;
                lblStatus.Text = $"Fighting! ({struggleClicksDone}/{struggleClicksNeeded})";
                if (struggleClicksDone >= struggleClicksNeeded)
                {
                    // success
                    if (struggleTimer != null)
                        struggleTimer.Stop();
                    inStruggle = false;
                    CompleteCatch();
                }
            }
            else if (fishOnHook)
            {
                // Normal single-click catch path
                CompleteCatch();
            }
            else
            {
                lblStatus.Text = "Too early! No fish.";
            }

            // Do not clear fishing state here — only clear when a catch completes or the fish gets away.
        }

        private Fish PickRandomFish()
        {
            // Weight chances by rarity; premium bait increases chance for bigger fish
            // Build a weighted list
            var weighted = new System.Collections.Generic.List<Fish>();
            foreach (var f in fishTypes)
            {
                int weight = 1;
                // larger fish get higher base weight with better rod/bait
                if (f.Weight >= 10) weight = havePremiumBait ? 10 : 3;
                else if (f.Weight >= 5) weight = havePremiumBait ? 8 : 4;
                else if (f.Weight >= 2) weight = 6;
                else if (f.Weight >= 1) weight = 4;
                else weight = 2;

                // rodLevel increases chance slightly
                weight += (rodLevel - 1);

                for (int i = 0; i < weight; i++)
                    weighted.Add(f);
            }

            if (weighted.Count == 0) return fishTypes[0];
            return weighted[rand.Next(weighted.Count)];
        }

        // Complete the catch process using precomputed mutation multipliers
        private void CompleteCatch()
        {
            if (currentFish == null)
            {
                lblStatus.Text = "Strange: no fish to catch.";
                return;
            }

            // stop any timers related to catching
            if (struggleTimer != null && struggleTimer.Enabled)
                struggleTimer.Stop();
            if (escapeTimer != null && escapeTimer.Enabled)
                escapeTimer.Stop();

            score++;
            caughtIndex++;

            int finalPrice = (int)Math.Ceiling(currentFish.Price * pendingPriceMultiplier);
            double finalWeight = currentFish.Weight * pendingWeightMultiplier;

            money += finalPrice;

            // apply any bad mutation penalty
            if (pendingPenalty > 0)
            {
                money -= pendingPenalty;
                if (money < 0) money = 0;
                lblStatus.Text += $" (Penalty: -{pendingPenalty}c)";
            }

            lblStatus.Text = $"You caught #{caughtIndex} {currentFish.Name} (Type #{currentFish.Index})";
            if (pendingMutation != "None")
            {
                lblStatus.Text += $" - Mutation: {pendingMutation}!";
            }
            lblStatus.Text += $" Weight: {finalWeight:0.00}kg Sell: {finalPrice}c";

            lblScore.Text = "Score: " + score;
            lblMoney.Text = "Coins: " + money;

            // clear current fish and reset state
            currentFish = null;
            pendingMutation = "None";
            pendingPriceMultiplier = 1.0;
            pendingWeightMultiplier = 1.0;
            pendingPenalty = 0;
            inStruggle = false;
            // finalize fishing state
            isFishing = false;
            fishOnHook = false;
        }

        private void UpdateUI()
        {
            lblScore.Text = "Score: " + score;
            lblMoney.Text = "Coins: " + money;
            // populate shop list
            if (lstShop != null)
            {
                lstShop.Items.Clear();
                foreach (var f in fishTypes)
                {
                    lstShop.Items.Add(f.ToString());
                }
            }
        }

        // Draw a simple water-like pattern and set it as the PictureWater image.
        private void SetWaterImage()
        {
            try
            {
                int w = (PictureWater?.Width > 0) ? PictureWater.Width : 400;
                int h = (PictureWater?.Height > 0) ? PictureWater.Height : 300;
                var bmp = new Bitmap(w, h);
                using (var g = Graphics.FromImage(bmp))
                {
                    // Base gradient
                    using (var brush = new LinearGradientBrush(new Rectangle(0, 0, w, h), Color.FromArgb(180, 220, 245), Color.FromArgb(120, 190, 235), LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(brush, 0, 0, w, h);
                    }

                    // Soft darker bands to give depth
                    using (var bandBrush = new SolidBrush(Color.FromArgb(30, 0, 80, 140)))
                    {
                        for (int y = 0; y < h; y += 24)
                        {
                            g.FillRectangle(bandBrush, 0, y, w, 6);
                        }
                    }

                    // Wavy highlights
                    using (var pen = new Pen(Color.FromArgb(140, 255, 255, 255), 6))
                    {
                        pen.LineJoin = LineJoin.Round;
                        for (int i = 0; i < 6; i++)
                        {
                            var path = new GraphicsPath();
                            var pts = new Point[6];
                            int yOffset = 20 + i * (h - 40) / 5;
                            for (int j = 0; j < pts.Length; j++)
                            {
                                int x = j * (w / (pts.Length - 1));
                                int y = yOffset + (int)(12 * Math.Sin((j + i * 0.7) * 1.5));
                                pts[j] = new Point(x, y);
                            }
                            path.AddCurve(pts);
                            g.DrawPath(pen, path);
                            path.Dispose();
                        }
                    }
                }

                PictureWater.Image = bmp;
                PictureWater.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            catch
            {
                // silently ignore drawing errors to avoid crashing initialization
            }
        }

        private void btnShop_Click(object sender, EventArgs e)
        {
            pnlShop.Visible = true;
            UpdateUI();
        }

        private void btnCloseShop_Click(object sender, EventArgs e)
        {
            pnlShop.Visible = false;
        }

        private void btnBuyRod_Click(object sender, EventArgs e)
        {
            const int rodCost = 50;
            if (money >= rodCost)
            {
                money -= rodCost;
                rodLevel++;
                lblStatus.Text = "Bought better rod!";
            }
            else
            {
                lblStatus.Text = "Not enough coins for rod.";
            }
            UpdateUI();
        }

        private void btnBuyBait_Click(object sender, EventArgs e)
        {
            const int baitCost = 20;
            if (money >= baitCost)
            {
                money -= baitCost;
                havePremiumBait = true;
                lblStatus.Text = "Bought premium bait!";
            }
            else
            {
                lblStatus.Text = "Not enough coins for bait.";
            }
            UpdateUI();
        }

        // Show mutations panel
        private void btnMutations_Click(object sender, EventArgs e)
        {
            try
            {
                // ensure shop is hidden to avoid overlap
                if (pnlShop != null) pnlShop.Visible = false;
                if (pnlMutations != null)
                {
                    pnlMutations.Visible = true;
                    PopulateMutationsList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening mutations: " + ex.Message);
            }
        }

        private void btnCloseMutations_Click(object sender, EventArgs e)
        {
            if (pnlMutations != null)
                pnlMutations.Visible = false;
        }

        private void PopulateMutationsList()
        {
            if (lstMutations == null) return;
            lstMutations.Items.Clear();
            // list known mutations and their effects
            lstMutations.Items.Add("Enchanted - Very rare. Price x8, Weight x1.5");
            lstMutations.Items.Add("Golden - Rare. Price x6, Weight x1.2");
            lstMutations.Items.Add("Giant - Uncommon. Price x4, Weight x1.75");
            lstMutations.Items.Add("Rare Pattern - Uncommon. Price x2.5");
            lstMutations.Items.Add("Diseased - Bad mutation. Price x0.5. You lose coins equal to base price.");
            lstMutations.Items.Add("Mangled - Worse mutation. Price x0.2. You lose 1.5x base price.");
            lstMutations.Items.Add("None - No mutation.");
        }

      
    }
}
