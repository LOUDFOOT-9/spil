namespace Spil; 

// ═══════════════════════════════════════════════════════════════
// NEDARVNING
// ═══════════════════════════════════════════════════════════════
// MainForm arver fra Form (base class)
// MainForm får alle public/protected members fra Form klassen
// Dette er single inheritance - C# tillader kun én base class

public partial class MainForm : Form
{
    // ═══════════════════════════════════════════════════════════════
    // PUBLIC/PROTECTED/PRIVATE FELTER I EN KLASSE
    // ═══════════════════════════════════════════════════════════════
    // PRIVATE: Kun tilgængelig inde i denne klasse
    // Bruges til intern state som ikke skal være tilgængelig udefra

    private long clicks = 0;
    private long clickPower = 1;
    private long autoClickersOwned = 0;
    private long coins = 0;

    // PRIVATE CONST: Konstanter der kun bruges internt i klassen
    private const int BaseAutoClickerCost = 10;
    private const int BaseClickPowerCost = 5;
    private const double CostMultiplier = 1.15; // 15% increase per purchase

    private int buyQuantity = 1; // Current buy quantity (1, 10, 100, or MAX)

    // PRIVATE: Controls er private fordi de kun skal tilgås inde i klassen
    private Button clickButton = null!;
    private Label clickCountLabel = null!;
    private Label coinsLabel = null!;
    private Label clickPowerLabel = null!;
    private Label autoClickerLabel = null!;
    private Button buyAutoClickerButton = null!;
    private Button buyClickPowerButton = null!;
    private System.Windows.Forms.Timer autoClickTimer = null!;

    // Buy quantity buttons
    private Button buy1xButton = null!;
    private Button buy10xButton = null!;
    private Button buy100xButton = null!;
    private Button buyMaxButton = null!;

    // ═══════════════════════════════════════════════════════════════
    // CONSTRUCTOR
    // ═══════════════════════════════════════════════════════════════
    // PUBLIC Constructor: Kaldes når du opretter en ny instans
    // new MainForm() kalder denne constructor
    // Initialiserer objektets state

    public MainForm()
    {
        InitializeComponent();
        InitializeAutoClickTimer();
    }

    // ═══════════════════════════════════════════════════════════════
    // PRIVATE METHODS
    // ═══════════════════════════════════════════════════════════════
    // Disse metoder kan kun kaldes inde i MainForm klassen

    private void InitializeComponent()
    {
        this.Text = "Clicker Game";
        this.Size = new Size(700, 700);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(45, 45, 48);

        // Main click button
        clickButton = new Button
        {
            Size = new Size(300, 150),
            Text = "🖱️ CLICK ME!",
            Location = new Point(200, 50),
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            BackColor = Color.FromArgb(0, 122, 204),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        clickButton.FlatAppearance.BorderSize = 0;
        clickButton.Click += ClickButton_Click;
        this.Controls.Add(clickButton);

        // Click count label
        clickCountLabel = new Label
        {
            Text = "Clicks: 0",
            Size = new Size(500, 40),
            Location = new Point(100, 220),
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(clickCountLabel);

        // Coins label
        coinsLabel = new Label
        {
            Text = "💰 Coins: 0",
            Size = new Size(500, 35),
            Location = new Point(100, 260),
            Font = new Font("Segoe UI", 14),
            ForeColor = Color.Gold,
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(coinsLabel);

        // Click power label
        clickPowerLabel = new Label
        {
            Text = "Click Power: 1",
            Size = new Size(500, 30),
            Location = new Point(100, 300),
            Font = new Font("Segoe UI", 12),
            ForeColor = Color.LightGreen,
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(clickPowerLabel);

        // Auto clicker label
        autoClickerLabel = new Label
        {
            Text = "⚙️ Auto-Clickers: 0 (0/sec)",
            Size = new Size(500, 30),
            Location = new Point(100, 330),
            Font = new Font("Segoe UI", 12),
            ForeColor = Color.LightBlue,
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(autoClickerLabel);

        // Buy quantity section header
        Label buyQuantityLabel = new Label
        {
            Text = "BUY QUANTITY",
            Size = new Size(150, 25),
            Location = new Point(20, 375),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.Orange,
            TextAlign = ContentAlignment.MiddleLeft
        };
        this.Controls.Add(buyQuantityLabel);

        // Buy 1x button
        buy1xButton = new Button
        {
            Text = "x1",
            Size = new Size(60, 40),
            Location = new Point(20, 405),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            BackColor = Color.FromArgb(0, 122, 204),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Tag = 1
        };
        buy1xButton.FlatAppearance.BorderSize = 2;
        buy1xButton.FlatAppearance.BorderColor = Color.Yellow;
        buy1xButton.Click += BuyQuantityButton_Click;
        this.Controls.Add(buy1xButton);

        // Buy 10x button
        buy10xButton = new Button
        {
            Text = "x10",
            Size = new Size(60, 40),
            Location = new Point(90, 405),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            BackColor = Color.FromArgb(0, 122, 204),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Tag = 10
        };
        buy10xButton.FlatAppearance.BorderSize = 0;
        buy10xButton.Click += BuyQuantityButton_Click;
        this.Controls.Add(buy10xButton);

        // Buy 100x button
        buy100xButton = new Button
        {
            Text = "x100",
            Size = new Size(60, 40),
            Location = new Point(160, 405),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            BackColor = Color.FromArgb(0, 122, 204),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Tag = 100
        };
        buy100xButton.FlatAppearance.BorderSize = 0;
        buy100xButton.Click += BuyQuantityButton_Click;
        this.Controls.Add(buy100xButton);

        // Buy MAX button
        buyMaxButton = new Button
        {
            Text = "MAX",
            Size = new Size(60, 40),
            Location = new Point(230, 405),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            BackColor = Color.FromArgb(0, 122, 204),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Tag = -1 // -1 represents MAX
        };
        buyMaxButton.FlatAppearance.BorderSize = 0;
        buyMaxButton.Click += BuyQuantityButton_Click;
        this.Controls.Add(buyMaxButton);

        // Upgrades section header
        Label upgradesLabel = new Label
        {
            Text = "=== UPGRADES ===",
            Size = new Size(500, 30),
            Location = new Point(100, 460),
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.Orange,
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(upgradesLabel);

        // Buy click power button
        buyClickPowerButton = new Button
        {
            Text = $"⚡ Click Power (Owned: 0)",
            Size = new Size(500, 60),
            Location = new Point(100, 500),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            BackColor = Color.FromArgb(76, 175, 80),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        buyClickPowerButton.FlatAppearance.BorderSize = 0;
        buyClickPowerButton.Click += BuyClickPowerButton_Click;
        this.Controls.Add(buyClickPowerButton);

        // Buy auto clicker button
        buyAutoClickerButton = new Button
        {
            Text = $"🤖 Auto-Clicker (Owned: 0)",
            Size = new Size(500, 60),
            Location = new Point(100, 570),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            BackColor = Color.FromArgb(156, 39, 176),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        buyAutoClickerButton.FlatAppearance.BorderSize = 0;
        buyAutoClickerButton.Click += BuyAutoClickerButton_Click;
        this.Controls.Add(buyAutoClickerButton);

        UpdateUI();
    }

    private void InitializeAutoClickTimer()
    {
        autoClickTimer = new System.Windows.Forms.Timer
        {
            Interval = 1000 // 1 second
        };
        autoClickTimer.Tick += AutoClickTimer_Tick;
        autoClickTimer.Start();
    }

    // ═══════════════════════════════════════════════════════════════
    // POLYMORFI
    // ═══════════════════════════════════════════════════════════════
    // Event handlers bruger polymorfi - "object? sender" kan være
    // enhver type objekt (Button, Label, osv.)
    // Vi behandler forskellige objekter gennem samme interface

    private void ClickButton_Click(object? sender, EventArgs e)
    {
        clicks += clickPower;
        coins += clickPower;

        // Button animation effect
        clickButton.BackColor = Color.FromArgb(0, 150, 255);
        Task.Delay(100).ContinueWith(_ => 
        {
            if (!clickButton.IsDisposed)
            {
                clickButton.Invoke(() => clickButton.BackColor = Color.FromArgb(0, 122, 204));
            }
        });

        UpdateUI();
    }

    // ═══════════════════════════════════════════════════════════════
    // POLYMORFI
    // ═══════════════════════════════════════════════════════════════
    // "sender is Button" tjekker om sender faktisk er en Button
    // "button.Tag is int" tjekker om Tag er en int
    // Dette er runtime polymorfi - vi finder objektets faktiske type

    private void BuyQuantityButton_Click(object? sender, EventArgs e)
    {
        if (sender is Button button && button.Tag is int quantity)
        {
            buyQuantity = quantity;
            UpdateBuyQuantityButtons();
            UpdateUI();
        }
    }

    private void UpdateBuyQuantityButtons()
    {
        // Reset all borders
        buy1xButton.FlatAppearance.BorderSize = 0;
        buy10xButton.FlatAppearance.BorderSize = 0;
        buy100xButton.FlatAppearance.BorderSize = 0;
        buyMaxButton.FlatAppearance.BorderSize = 0;

        // Highlight selected button
        if (buyQuantity == 1)
            buy1xButton.FlatAppearance.BorderSize = 2;
        else if (buyQuantity == 10)
            buy10xButton.FlatAppearance.BorderSize = 2;
        else if (buyQuantity == 100)
            buy100xButton.FlatAppearance.BorderSize = 2;
        else if (buyQuantity == -1)
            buyMaxButton.FlatAppearance.BorderSize = 2;

        // Set border color for highlighted button
        buy1xButton.FlatAppearance.BorderColor = Color.Yellow;
        buy10xButton.FlatAppearance.BorderColor = Color.Yellow;
        buy100xButton.FlatAppearance.BorderColor = Color.Yellow;
        buyMaxButton.FlatAppearance.BorderColor = Color.Yellow;
    }

    // ═══════════════════════════════════════════════════════════════
    // FUNCTION OVERLOAD EKSEMPEL
    // ═══════════════════════════════════════════════════════════════
    // CalculateCost har forskellige parametre (quantity kan være int eller -1)
    // CalculateMaxAffordable har forskellige parametre end CalculateCost
    // Samme koncept, forskellige signatures

    private long CalculateCost(long baseCost, long currentOwned, int quantity)
    {
        if (quantity == -1) // MAX
        {
            return -1; // Will be calculated in the buy method
        }

        long totalCost = 0;
        for (int i = 0; i < quantity; i++)
        {
            totalCost += (long)(baseCost * Math.Pow(CostMultiplier, currentOwned + i));
        }
        return totalCost;
    }

    private int CalculateMaxAffordable(long baseCost, long currentOwned, long availableCoins)
    {
        int count = 0;
        long totalCost = 0;

        while (true)
        {
            long nextCost = (long)(baseCost * Math.Pow(CostMultiplier, currentOwned + count));
            if (totalCost + nextCost > availableCoins)
                break;
            totalCost += nextCost;
            count++;

            if (count > 10000) // Safety limit
                break;
        }

        return count;
    }

    private void BuyClickPowerButton_Click(object? sender, EventArgs e)
    {
        int quantityToBuy = buyQuantity;

        if (buyQuantity == -1) // MAX
        {
            quantityToBuy = CalculateMaxAffordable(BaseClickPowerCost, clickPower - 1, coins);
            if (quantityToBuy == 0)
            {
                MessageBox.Show("Not enough coins!", "Upgrade Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        long cost = CalculateCost(BaseClickPowerCost, clickPower - 1, quantityToBuy);

        if (coins >= cost)
        {
            coins -= cost;
            clickPower += quantityToBuy;
            UpdateUI();
            FlashButton(buyClickPowerButton, Color.FromArgb(76, 175, 80));
        }
        else
        {
            MessageBox.Show("Not enough coins!", "Upgrade Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BuyAutoClickerButton_Click(object? sender, EventArgs e)
    {
        int quantityToBuy = buyQuantity;

        if (buyQuantity == -1) // MAX
        {
            quantityToBuy = CalculateMaxAffordable(BaseAutoClickerCost, autoClickersOwned, coins);
            if (quantityToBuy == 0)
            {
                MessageBox.Show("Not enough coins!", "Upgrade Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        long cost = CalculateCost(BaseAutoClickerCost, autoClickersOwned, quantityToBuy);

        if (coins >= cost)
        {
            coins -= cost;
            autoClickersOwned += quantityToBuy;
            UpdateUI();
            FlashButton(buyAutoClickerButton, Color.FromArgb(156, 39, 176));
        }
        else
        {
            MessageBox.Show("Not enough coins!", "Upgrade Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void AutoClickTimer_Tick(object? sender, EventArgs e)
    {
        if (autoClickersOwned > 0)
        {
            clicks += autoClickersOwned * clickPower;
            coins += autoClickersOwned * clickPower;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        clickCountLabel.Text = $"Clicks: {clicks:N0}";
        coinsLabel.Text = $"💰 Coins: {coins:N0}";
        clickPowerLabel.Text = $"Click Power: {clickPower:N0}";
        autoClickerLabel.Text = $"⚙️ Auto-Clickers: {autoClickersOwned:N0} ({autoClickersOwned * clickPower:N0}/sec)";

        // Calculate costs for display
        int clickPowerQty = buyQuantity == -1 ? CalculateMaxAffordable(BaseClickPowerCost, clickPower - 1, coins) : buyQuantity;
        int autoClickerQty = buyQuantity == -1 ? CalculateMaxAffordable(BaseAutoClickerCost, autoClickersOwned, coins) : buyQuantity;

        long clickPowerCost = buyQuantity == -1 && clickPowerQty > 0 ? CalculateCost(BaseClickPowerCost, clickPower - 1, clickPowerQty) : CalculateCost(BaseClickPowerCost, clickPower - 1, buyQuantity);
        long autoClickerCost = buyQuantity == -1 && autoClickerQty > 0 ? CalculateCost(BaseAutoClickerCost, autoClickersOwned, autoClickerQty) : CalculateCost(BaseAutoClickerCost, autoClickersOwned, buyQuantity);

        string quantityText = buyQuantity == -1 ? $"MAX ({clickPowerQty}x)" : $"{buyQuantity}x";
        string quantityText2 = buyQuantity == -1 ? $"MAX ({autoClickerQty}x)" : $"{buyQuantity}x";

        buyClickPowerButton.Text = $"⚡ Click Power ({quantityText})\nOwned: {clickPower - 1} | Cost: {clickPowerCost:N0} coins";
        buyAutoClickerButton.Text = $"🤖 Auto-Clicker ({quantityText2})\nOwned: {autoClickersOwned} | Cost: {autoClickerCost:N0} coins";

        buyClickPowerButton.Enabled = coins >= clickPowerCost && clickPowerQty > 0;
        buyAutoClickerButton.Enabled = coins >= autoClickerCost && autoClickerQty > 0;
    }

    private async void FlashButton(Button button, Color originalColor)
    {
        button.BackColor = Color.White;
        await Task.Delay(100);
        if (!button.IsDisposed)
        {
            button.BackColor = originalColor;
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // FUNCTION OVERRIDE
    // ═══════════════════════════════════════════════════════════════
    // Dispose er en VIRTUAL metode i Form base class
    // Vi OVERRIDER den her for at tilføje custom cleanup logik
    // "override" keyword fortæller at vi erstatter base implementation
    // Vi kalder "base.Dispose(disposing)" for at køre parent's cleanup også

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            autoClickTimer?.Stop();
            autoClickTimer?.Dispose();
        }
        base.Dispose(disposing);
    }
}
