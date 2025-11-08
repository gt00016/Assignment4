using System;
using System.Drawing;
using System.Windows.Forms;

namespace Assignment4
{
    public class DeckForm : Form
    {
        private frmAssignment4.Deck deck;
        private Label lblCards;
        private ListBox deckListBox;
        private PictureBox cardPictureBox;
        private Button btnUp;
        private System.ComponentModel.IContainer components;
        private Button btnDown;

        public DeckForm(frmAssignment4.Deck deck)
        {
            this.deck = deck ?? throw new ArgumentNullException(nameof(deck));
            InitializeComponent();
            Load += DeckForm_Load;
        }

        private void InitializeComponent()
        {
            lblCards = new Label();
            deckListBox = new ListBox();
            cardPictureBox = new PictureBox();
            btnUp = new Button();
            btnDown = new Button();
            ((System.ComponentModel.ISupportInitialize)cardPictureBox).BeginInit();
            SuspendLayout();
            
            lblCards.Location = new Point(232, 24);
            lblCards.Name = "lblCards";
            lblCards.Size = new Size(63, 31);
            lblCards.TabIndex = 0;
            lblCards.Text = "&Cards";
           
            deckListBox.ItemHeight = 25;
            deckListBox.Location = new Point(195, 58);
            deckListBox.Name = "deckListBox";
            deckListBox.Size = new Size(150, 204);
            deckListBox.TabIndex = 1;
            deckListBox.SelectedIndexChanged += DeckListBox_SelectedIndexChanged;
           
            cardPictureBox.BorderStyle = BorderStyle.FixedSingle;
            cardPictureBox.Location = new Point(44, 58);
            cardPictureBox.Name = "cardPictureBox";
            cardPictureBox.Size = new Size(117, 170);
            cardPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            cardPictureBox.TabIndex = 2;
            cardPictureBox.TabStop = false;
           
            btnUp.Location = new Point(365, 85);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(100, 39);
            btnUp.TabIndex = 3;
            btnUp.Text = "&Up";
            btnUp.Click += BtnUp_Click;
            
            btnDown.Location = new Point(365, 158);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(100, 38);
            btnDown.TabIndex = 4;
            btnDown.Text = "&Down";
            btnDown.Click += BtnDown_Click;
            
            ClientSize = new Size(557, 314);
            Controls.Add(lblCards);
            Controls.Add(deckListBox);
            Controls.Add(cardPictureBox);
            Controls.Add(btnUp);
            Controls.Add(btnDown);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DeckForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Deck";
            ((System.ComponentModel.ISupportInitialize)cardPictureBox).EndInit();
            ResumeLayout(false);
        }

        private void DeckForm_Load(object? sender, EventArgs e)
        {
            UpdateDeck();
        }

        
        public void UpdateDeck()
        {
            int previousIndex = deckListBox.SelectedIndex;
            deckListBox.Items.Clear();
            for (int i = 0; i < deck.Count; i++)
            {
                deckListBox.Items.Add(deck.GetCard(i));
            }

            if (previousIndex >= 0 && previousIndex < deckListBox.Items.Count)
                deckListBox.SetSelected(previousIndex, true);
        }

        private void DeckListBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            frmAssignment4.Card? card = (frmAssignment4.Card?)deckListBox.SelectedItem;
            cardPictureBox.Image = card?.CardImage;
        }

        private void BtnUp_Click(object? sender, EventArgs e)
        {
            int idx = deckListBox.SelectedIndex;
            if (idx <= 0) return; 
            int newIndex = idx - 1;

            deck.SwapCards(idx, newIndex);
            UpdateDeck();
            if (newIndex >= 0 && newIndex < deckListBox.Items.Count)
            {
                deckListBox.SetSelected(newIndex, true);
            }
        }

        private void BtnDown_Click(object? sender, EventArgs e)
        {
            int idx = deckListBox.SelectedIndex;
            if (idx < 0) return; 
            int newIndex = idx + 1;
            if (newIndex >= deckListBox.Items.Count) return; 

            deck.SwapCards(idx, newIndex);
            UpdateDeck();
            if (newIndex >= 0 && newIndex < deckListBox.Items.Count)
            {
                deckListBox.SetSelected(newIndex, true);
            }
        }
    }
}