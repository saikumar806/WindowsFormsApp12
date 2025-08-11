using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp12
{
    /*
     * Windows Form (WinForms ) os a UI framework used to build rich desktop applications for 
     * windows using .net. Its known for its drag and drop visual designer in visual studio.
     * making it super intuitive for developers to create interactive user interfaces without needing to
     * write all the layout code manually.
     * 
     * KeyFeatures of Windows Forms:
     * Visual Designer: Easily design forms using Visual Studios toolbox.
     * Controls:Inculdes built in Controls like buttons,labels, textboxes ,
     * combo boxes and more.
     * Event Driven programming: Respond to user actions like clicks and key presses.
     * Custome Controls:Create your own controls using the usercontrol class.
     * DataBinding: Connect UI elements to data sources for dynamisc updates.
     * Graphics Support:Use GDI+ for frawing and rendering custome visuals.
     * 
     * 
     */
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username=txtUsername.Text;
            string password=txtPassword.Text;
            if (username == "sa" && password == "123")
            {
                MessageBox.Show("Login Sucessfull");
            }
            else
            {
                MessageBox.Show("Login Failed");
            }
        }
    }
}
