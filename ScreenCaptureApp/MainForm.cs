using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace ScreenCaptureApp
{
    public partial class MainForm : Form
    {
        private List<Rectangle> selectedRegions;
        private CancellationTokenSource cancellationTokenSource;
        private Thread captureThread;
        private List<Form> forms;

        public MainForm()
        {
            InitializeComponent();
            selectedRegions = new List<Rectangle>();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Resize += MainForm_Resize;
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            AdjustFlowLayoutSize();
        }

        private void AdjustFlowLayoutSize()
        {
            int buttonsPerRow = RegionPanel.ClientSize.Width / 120; // Adjust the width of each button
            int buttonWidth = (RegionPanel.ClientSize.Width - (buttonsPerRow - 1) * 10) / buttonsPerRow;
            int buttonHeight = 30; // Adjust as needed

            foreach (Control control in RegionPanel.Controls)
            {
                if (control is Button button)
                {
                    int buttonIndex = RegionPanel.Controls.IndexOf(button);
                    int row = buttonIndex / buttonsPerRow;
                    int col = buttonIndex % buttonsPerRow;

                    button.Size = new Size(buttonWidth, buttonHeight);
                    button.Location = new Point(10 + col * (buttonWidth + 10), 30 + row * (buttonHeight + 10));
                }
            }
        }
        private void CaptureScreen()
        {
            for (int i = 0; i < selectedRegions.Count; i++)
            {
                Rectangle currentRegion = selectedRegions[i];

                using (Bitmap bitmap = new Bitmap(currentRegion.Width, currentRegion.Height))
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.CopyFromScreen(currentRegion.Location, Point.Empty, currentRegion.Size);
                    bitmap.Save($"screenshot_{DateTime.Now:yyyyMMdd_HHmmss}_{i + 1}.png");
                }
            }
        }

        private void StartCapture()
        {
            cancellationTokenSource = new CancellationTokenSource();

            while (!cancellationTokenSource.Token.IsCancellationRequested)
            {
                CaptureScreen();
                Thread.Sleep(5000); // 5秒
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            cancellationTokenSource?.Cancel();
        }
        private void btnAddRegion_Click(object sender, EventArgs e)
        {
            using (var selectionForm = new ScreenSelectionForm())
            {
                if (selectionForm.ShowDialog() == DialogResult.OK)
                {
                    Rectangle selectedRegion = selectionForm.SelectedRegion;
                    selectedRegions.Add(selectedRegion);

                    // Create a new button to represent the added region
                    Button regionButton = new Button();
                    regionButton.Text = $"Region {selectedRegions.Count}";
                    regionButton.Tag = selectedRegion; // Store the corresponding region in the Tag property
                    regionButton.Click += RegionButton_Click; // Attach a click event handler
                    int buttonIndex = selectedRegions.Count - 1;
                    int buttonsPerRow = RegionPanel.Width / 120; // Adjust the width of each button
                    int buttonWidth = 100;
                    int buttonHeight = 30; // Adjust as needed
                    int row = buttonIndex / buttonsPerRow;
                    int col = buttonIndex % buttonsPerRow;

                    regionButton.Size = new Size(buttonWidth, buttonHeight);
                    regionButton.Location = new Point(10 + col * (buttonWidth + 10), row * (buttonHeight + 10));


                    RegionPanel.Controls.Add(regionButton); // Assuming you have a FlowLayoutPanel named flowLayoutPanel on your MainForm
                }
            }
        }

        private void btnStartCapture_Click(object sender, EventArgs e)
        {
            if (selectedRegions.Count == 0)
            {
                MessageBox.Show("請先選擇截圖區域。");
                return;
            }

            // 启动屏幕捕获线程
            captureThread = new Thread(StartCapture);
            captureThread.Start();
        }

        private void btnStopCapture_Click(object sender, EventArgs e)
        {
            cancellationTokenSource?.Cancel();

            MessageBox.Show("以關。");
        }
        private void RegionButton_Click(object sender, EventArgs e)
        { // Handle button click event (e.g., show information about the selected region)
            Button clickedButton = (Button)sender;
            Rectangle selectedRegion = (Rectangle)clickedButton.Tag;

            // Create a transparent form to overlay on the screen
            Form overlayForm = new Form();
            overlayForm.TransparencyKey = Color.Green;
            overlayForm.BackColor = Color.Green;
            overlayForm.FormBorderStyle = FormBorderStyle.None;
            overlayForm.WindowState = FormWindowState.Maximized;

            // Set the form's Paint event to draw the rectangle
            overlayForm.Paint += (s, pe) =>
            {
                using (Pen pen = new Pen(Color.Red, 2)) // You can customize the color and width of the rectangle
                {
                    pe.Graphics.DrawRectangle(pen, selectedRegion);
                }
            };

            // Show the overlay form
            overlayForm.Show();

            // Display the information about the selected region
            MessageBox.Show($"Region {selectedRegions.IndexOf(selectedRegion) + 1}: {selectedRegion}");

            // Close the overlay form when done
            overlayForm.Close();
        }

        private void btnShowAllRegion_Click(object sender, EventArgs e)
        {
            forms = new List<Form>();
            foreach (var selectedRegion in selectedRegions)
            {
                Button clickedButton = (Button)sender;

                // Create a transparent form to overlay on the screen
                Form overlayForm = new Form();
                overlayForm.TransparencyKey = Color.Green;
                overlayForm.BackColor = Color.Green;
                overlayForm.FormBorderStyle = FormBorderStyle.None;
                overlayForm.WindowState = FormWindowState.Maximized;

                // Set the form's Paint event to draw the rectangle
                overlayForm.Paint += (s, pe) =>
                {
                    using (Pen pen = new Pen(Color.Red, 2)) // You can customize the color and width of the rectangle
                    {
                        pe.Graphics.DrawRectangle(pen, selectedRegion);
                    }
                };

                // Show the overlay form
                forms.Add(overlayForm);
            }
            foreach (var form in forms)
            {
                form.Show();
            }
        }

        private void btnCloseAllRegion_Click(object sender, EventArgs e)
        {
            foreach (var form in forms)
            {
                form.Close();
            }
        }
    }
}
