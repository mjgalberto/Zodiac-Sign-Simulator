namespace Zodiac_Sign_App
{
    public partial class Form1 : Form
    {
        public int year;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Header.BackColor = Color.Transparent;
            Description.BackColor = Color.Transparent;
            ZodiacName.BackColor = Color.Transparent;
            label4.BackColor = Color.Transparent;
            ZodiacImage.BackColor = Color.Transparent;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Input_TextChanged(object sender, EventArgs e)
        {

        }

        private void Enter_Click(object sender, EventArgs e)
        {
            year = System.Convert.ToInt32(Input.Text);

            if (year % 12 == 0)
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Monkey.png");
                ZodiacName.Text = new string("Year of the Monkey");
                Description.Text = new string("TRAITS: Fun, energetic, & active.");
            }
            else if (year % 12 == 1)
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Rooster.png");
                ZodiacName.Text = new string("Year of the Rooster");
                Description.Text = new string("TRAITS: Independent, practical, & observant.");
            }
            else if (year % 12 == 2)
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Dog.png");
                ZodiacName.Text = new string("Year of the Dog");
                Description.Text = new string("TRAITS: Patient, kind, & faithful.");
            }
            else if (year % 12 == 3)
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Pig.png");
                ZodiacName.Text = new string("Year of the Pig");
                Description.Text = new string("TRAITS: Loving, tolerant, & honest.");
            }
            else if (year % 12 == 4)
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Rat.png");
                ZodiacName.Text = new string("Year of the Rat");
                Description.Text = new string("TRAITS: Smart, charming & persuasive.");
            }
            else if (year % 12 == 5)
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Ox.png");
                ZodiacName.Text = new string("Year of the Ox");
                Description.Text = new string("TRAITS: Kind, stubborn, and conservative.");
            }
            else if (year % 12 == 6)
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Tiger.png");
                ZodiacName.Text = new string("Year of the Tiger");
                Description.Text = new string("TRAITS: Authoritive, courageous, & intense.");
            }
            else if (year % 12 == 7)
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Rabbit.png");
                ZodiacName.Text = new string("Year of the Rabbit");
                Description.Text = new string("TRAITS: Popular, compassionate, & sincere.");
            }
            else if (year % 12 == 8)
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Dragon.png");
                ZodiacName.Text = new string("Year of the Dragon");
                Description.Text = new string("TRAITS: Energetic, fearless & charismatic.");
            }
            else if (year % 12 == 9)
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Snake.png");
                ZodiacName.Text = new string("Year of the Snake");
                Description.Text = new string("TRAITS: Charming, gregarous, & introverted.");
            }
            else if (year % 12 == 10)
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Horse.png");
                ZodiacName.Text = new string("Year of the Horse");
                Description.Text = new string("TRAITS: Energetic, independent, & impatient.");
            }
            else
            {
                ZodiacImage.Image = new Bitmap("C:\\Users\\Acer\\Pictures\\Zodiac Sign\\Goat.png");
                ZodiacName.Text = new string("Year of the Goat");
                Description.Text = new string("TRAITS: Shy, kind, & peaceful.");
            }


        }

        private void ZodiacName_Click(object sender, EventArgs e)
        {

        }
    }
}