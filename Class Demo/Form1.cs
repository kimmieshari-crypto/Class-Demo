using System;
using System.Windows.Forms;

namespace Class_Demo
{
    public partial class FormMain : Form
    {
        public FormMain() => InitializeComponent();

        // Create 10 professor objects that any method in this code behind on our GUI form can use
        private Population.Child_Class_Professor object_Professor_Tony = new("Tony", "Hinton");
        private Population.Child_Class_Professor object_Professor_Kim = new Population.Child_Class_Professor("Kim", "Ward");
        private Population.Child_Class_Professor object_Professor_Jill = new Population.Child_Class_Professor("Jill", "Caddington");
        private Population.Child_Class_Professor object_Professor_Bill = new Population.Child_Class_Professor("Bill", "White");
        private Population.Child_Class_Professor object_Professor_Thomas = new Population.Child_Class_Professor("Thomas", "Hinds");
        private Population.Child_Class_Professor object_Professor_Claire = new Population.Child_Class_Professor("Claire", "Smith");
        private Population.Child_Class_Professor object_Professor_Billy = new Population.Child_Class_Professor("Billy", "Fort");
        private Population.Child_Class_Professor object_Professor_Eddie = new Population.Child_Class_Professor("Eddie", "Wright");
        private static readonly Population.Child_Class_Professor child_Class_Professor = new("Jasmine", "Washington");
        private Population.Child_Class_Professor object_Professor_Jasmine = child_Class_Professor;
        private Population.Child_Class_Professor object_Professor_Ariel = new Population.Child_Class_Professor("Ariel", "Bright");

        private void buttonStartCampusFeed_Click(object sender, EventArgs e)
        {
            // Next class start here and step this.
            textBoxCampusFeed.Text = object_Professor_Tony.Move("Library");
            textBoxCampusFeed.Text = textBoxCampusFeed.Text + object_Professor_Kim.Move("Cafe");
            textBoxCampusFeed.Text = textBoxCampusFeed.Text + object_Professor_Jill.Move("Classroom 1000");
            textBoxCampusFeed.Text = textBoxCampusFeed.Text + object_Professor_Bill.Move("Parking Lot");
            textBoxCampusFeed.Text = textBoxCampusFeed.Text + object_Professor_Thomas.Move("Office");
            textBoxCampusFeed.Text = textBoxCampusFeed.Text + object_Professor_Claire.Move("Gym");
            textBoxCampusFeed.Text = textBoxCampusFeed.Text + object_Professor_Billy.Move("Auditorium");
            textBoxCampusFeed.Text = textBoxCampusFeed.Text + object_Professor_Eddie.Move("Bookstore");
            textBoxCampusFeed.Text = textBoxCampusFeed.Text + object_Professor_Jasmine.Move("Student Union");
            textBoxCampusFeed.Text = textBoxCampusFeed.Text + object_Professor_Ariel.Move("Dorms");

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Optional: initialization code when form loads
        }

        // Added missing TextChanged event handler referenced by the designer
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // No action needed currently. This prevents CS0103 when the designer wires the event.
        }

    }
}
