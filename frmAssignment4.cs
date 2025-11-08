using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Assignment4
{
    public partial class frmAssignment4 : Form
    {
        private const int HAND_SIZE = 5;
        private const int NO_CARDS = -1;
        private const string CARD_FOLDER_NAME = "CardImages";
        private const string SAVE_DEFAULT_EXT = "txt";
        private const string SAVE_FILTER = "Text Files|*.txt|All Files|*.*";

        private Deck carddeck;
        private Card[] hand = new Card[HAND_SIZE];

        private ImageList imgListCards = new ImageList();
        private OpenFileDialog openFileDialog = new OpenFileDialog();
        private SaveFileDialog saveFileDialog = new SaveFileDialog();

        private CheckBox[] chkKeep;
        private PictureBox[] cardPictures;

        private Random rand = new Random();

        private DeckForm? deckForm;

        public frmAssignment4()
        {
            InitializeComponent();
            carddeck = new Deck(imgListCards);
        }

        private void frmAssignment4_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            chkKeep = new CheckBox[] { chkKeep1, chkKeep2, chkKeep3, chkKeep4, chkKeep5 };
            cardPictures = new PictureBox[] { pictureBox1, pictureBox2, pictureBox3, pictureBox4, pictureBox5 };

            saveFileDialog.InitialDirectory = Application.StartupPath;
            saveFileDialog.DefaultExt = SAVE_DEFAULT_EXT;
            saveFileDialog.Filter = SAVE_FILTER;

            openFileDialog.InitialDirectory = Application.StartupPath;
            openFileDialog.DefaultExt = SAVE_DEFAULT_EXT;
            openFileDialog.Filter = SAVE_FILTER;

            imgListCards.ImageSize = new Size(120, 170);
            imgListCards.ColorDepth = ColorDepth.Depth32Bit;

            LoadCardImages();

            carddeck.Shuffle();
            deckForm?.UpdateDeck();

            for (int i = 0; i < HAND_SIZE; i++)
            {
                if (i < imgListCards.Images.Count)
                {
                    Image? img = null;
                    try { img = imgListCards.Images[i]; } catch { img = null; }

                    string? key = null;
                    try { key = imgListCards.Images.Keys[i]; } catch { key = null; }

                    hand[i] = new Card(i, key, img);
                    cardPictures[i].Image = hand[i].CardImage;
                }
                else
                {
                    hand[i] = Card.NoCard;
                    cardPictures[i].Image = null;
                }
            }

            for (int i = 0; i < HAND_SIZE; i++)
            {
                int index = i;
                cardPictures[i].Click += (s, ev) =>
                {
                    chkKeep[index].Checked = !chkKeep[index].Checked;
                };

                cardPictures[i].TabStop = false;
            }
        }

        public class Card
        {
            public int Id { get; }
            public string Name { get; }
            public Image? CardImage { get; }

            public Card(int id, string? name, Image? image)
            {
                Id = id;
                CardImage = image;

                // Use provided name only if it looks human-friendly (contains a space).
                // Otherwise derive "Rank of Suit" from Id.
                if (!string.IsNullOrWhiteSpace(name) && name.Contains(' '))
                    Name = name!;
                else
                    Name = GetNameFromId(id);
            }

            public static readonly Card NoCard = new Card(-1, "No Card", null);

            public override string ToString()
            {
                return Name;
            }

            private static string GetNameFromId(int id)
            {
                if (id < 0) return "No Card";

                string[] ranks = { "Ace", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King" };
                string[] suits = { "Clubs", "Diamonds", "Hearts", "Spades" };

                int rankIndex = id % 13;
                int suitIndex = id / 13;
                if (suitIndex < 0 || suitIndex >= suits.Length) return $"Card {id}";

                return $"{ranks[rankIndex]} of {suits[suitIndex]}";
            }
        }

        public class Deck
        {
            private List<Card> cards;
            private ImageList imageList;

            public Deck(ImageList imageList)
            {
                this.imageList = imageList;
                cards = new List<Card>();
            }

            public void Shuffle()
            {
                cards.Clear();

                for (int i = 0; i < imageList.Images.Count; i++)
                {
                    Image? img = null;
                    string? key = null;
                    try { img = imageList.Images[i]; } catch { img = null; }
                    try { key = imageList.Images.Keys[i]; } catch { key = null; }

                    cards.Add(new Card(i, key, img));
                }

                // shuffle
                Random localRand = new Random();
                for (int i = cards.Count - 1; i > 0; i--)
                {
                    int j = localRand.Next(i + 1);
                    (cards[i], cards[j]) = (cards[j], cards[i]);
                }
            }

            public Card DealCard()
            {
                if (cards.Count > 0)
                {
                    Card top = cards[0];
                    cards.RemoveAt(0);
                    return top;
                }
                return Card.NoCard;
            }

            public void Remove(int id)
            {
                if (id < 0) return;
                cards.RemoveAll(c => c.Id == id);
            }

            public bool SaveHand(String filename, Card[] hand)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(filename))
                    {
                        foreach (Card c in hand)
                        {
                            sw.WriteLine(c == null ? "-1" : c.Id.ToString());
                        }
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            public bool LoadHand(String filename, Card[] hand)
            {
                try
                {
                    using (StreamReader sr = new StreamReader(filename))
                    {
                        for (int i = 0; i < hand.Length; i++)
                        {
                            if (sr.EndOfStream) break;
                            string line = sr.ReadLine();
                            if (!int.TryParse(line, out int id))
                                id = -1;

                            if (id < 0 || id >= imageList.Images.Count)
                            {
                                hand[i] = Card.NoCard;
                            }
                            else
                            {
                                Image? img = null;
                                try { img = imageList.Images[id]; } catch { img = null; }

                                string? key = null;
                                try { key = imageList.Images.Keys[id]; } catch { key = null; }

                                hand[i] = new Card(id, key, img);
                            }
                        }
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            public int Count => cards.Count;

            public Card GetCard(int index)
            {
                if (index < 0 || index >= cards.Count) return Card.NoCard;
                return cards[index];
            }

            public void SwapCards(int index1, int index2)
            {
                if (index1 < 0 || index2 < 0) return;
                if (index1 >= cards.Count || index2 >= cards.Count) return;
                if (index1 == index2) return;

                Card tmp = cards[index1];
                cards[index1] = cards[index2];
                cards[index2] = tmp;
            }
        }

        private void btnDeal_Click(object sender, EventArgs e)
        {
            DealNewHand();
        }

        private void DealNewHand()
        {
            carddeck.Shuffle();
            deckForm?.UpdateDeck();

            for (int i = 0; i < HAND_SIZE; i++)
            {
                if (hand[i] != null && hand[i].Id != NO_CARDS && chkKeep[i].Checked)
                {
                    carddeck.Remove(hand[i].Id);
                }
            }

            for (int i = 0; i < HAND_SIZE; i++)
            {
                if (!chkKeep[i].Checked)
                {
                    hand[i] = carddeck.DealCard();
                }

                UpdatePictureForPosition(i);
            }
        }

        private void UpdatePictureForPosition(int pos)
        {
            if (pos < 0 || pos >= HAND_SIZE) return;
            cardPictures[pos].Image = hand[pos]?.CardImage;
        }

        private void LoadCardImages()
        {
            string cardImagesPath = Path.Combine(Application.StartupPath, CARD_FOLDER_NAME);

            imgListCards.Images.Clear();

            if (!Directory.Exists(cardImagesPath))
            {
                Directory.CreateDirectory(cardImagesPath);
                MessageBox.Show("CardImages folder created. Please add card images to this folder.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string[] files = Directory.GetFiles(cardImagesPath)
                .Where(f =>
                {
                    string ext = Path.GetExtension(f).ToLowerInvariant();
                    return ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp" || ext == ".gif";
                })
                .OrderBy(f => f)
                .ToArray();

            foreach (string file in files)
            {
                try
                {
                    using (Image img = Image.FromFile(file))
                    {
                        Image clone = new Bitmap(img);
                        string key = Path.GetFileNameWithoutExtension(file);
                        imgListCards.Images.Add(key, clone);
                    }
                }
                catch
                {
                }
            }
        }

        private void btnSaveHand_Click(object sender, EventArgs e)
        {
            saveFileDialog.InitialDirectory = Application.StartupPath;
            saveFileDialog.DefaultExt = SAVE_DEFAULT_EXT;
            saveFileDialog.Filter = SAVE_FILTER;

            DialogResult dr = saveFileDialog.ShowDialog();
            if (dr != DialogResult.OK) return;

            try
            {
                carddeck.SaveHand(saveFileDialog.FileName, hand);
            }
            catch (Exception)
            {
            }
        }

        private void btnLoadHand_Click(object sender, EventArgs e)
        {
            openFileDialog.InitialDirectory = Application.StartupPath;
            openFileDialog.DefaultExt = SAVE_DEFAULT_EXT;
            openFileDialog.Filter = SAVE_FILTER;

            DialogResult dr = openFileDialog.ShowDialog();
            if (dr != DialogResult.OK) return;

            try
            {
                for (int i = 0; i < HAND_SIZE; i++)
                {
                    chkKeep[i].Checked = false;
                }

                bool success = carddeck.LoadHand(openFileDialog.FileName, hand);

                for (int i = 0; i < HAND_SIZE; i++)
                {
                    UpdatePictureForPosition(i);
                }
            }
            catch (Exception)
            {
            }
        }

        private void btnShowDeck_Click(object sender, EventArgs e)
        {
            // If deckForm is null or has been closed, create a new one
            if (deckForm == null || deckForm.IsDisposed)
            {
                deckForm = new DeckForm(carddeck);
                deckForm.Owner = this;
            }

            // Only show if not already visible
            if (!deckForm.Visible)
            {
                deckForm.Show();
            }
            else
            {
                deckForm.BringToFront();
            }
        }

        private void btnDeal_Click_1(object sender, EventArgs e)
        {
            DealNewHand();
        }
    }
}


// I used Copilot to help explain and teach me code I had issues understanding.