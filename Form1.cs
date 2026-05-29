using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mzansi_Tech_Contractors_Payroll_Sytem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

            
            string name =txtName.Text;

           if

            (string.IsNullOrWhiteSpace(name))

            {
                MessageBox.Show("Please enter contractor name");
                return;

            }


            double hours;
            int dependents;

            try

            {
                
                hours = Convert.ToDouble(txtHours.Text.Trim());
                dependents = Convert.ToInt32(txtDependents.Text.Trim());
            }
            catch
            {
                MessageBox.Show("Please enter valid numeric values for hours and dependents");
                return;

            }

           if (hours < 0)

            {
                MessageBox.Show("Hours cannot be negative");
                return;

            }

            if(dependents < 0 || dependents > 10)
            {

                MessageBox.Show("Dependents must be between 0 and 10");
                return;
            }

         // Calculations

          double gross =hours * 950;
            double uif = gross * 0.01;
            double membership = gross * 0.13;
            double paye =2051.56;
          double total =uif + membership + paye;
           double net =gross - total;

           // Output 

           txtGross.Text =gross.ToString("F2");
            txtUIF.Text = uif.ToString("F2");
           txtMembership.Text =membership.ToString("F2"); 
          txtPAYE.Text =paye.ToString("F2");
            txtTotal.Text = total.ToString("F2");
            txtNet.Text =net.ToString("F2");

        }

        private void btnReset_Click(object sender, EventArgs e)
        {

            txtName.Clear();
           txtHours.Clear();
            txtDependents.Clear();

           txtGross.Clear();
            txtUIF.Clear();
           txtMembership.Clear();
           txtPAYE.Clear();
            txtTotal.Clear();
            txtNet.Clear();


        }

        private void btnExit_Click(object sender, EventArgs e)
        {
             Application.Exit();
        }

    
    }
}

    



            
        

