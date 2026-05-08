using System;
using System.Windows;

namespace BudgetBuddyApp
{
    // 1. ABSTRACT CLASS (Parent)
    public abstract class Expense
    {
        public double Income { get; set; }
        public abstract double CalculateAvailableBalance(double totalExpenses);
    }

    // 2. CHILD CLASS (Inheritance)
    public class BudgetCalc : Expense
    {
        public override double CalculateAvailableBalance(double totalExpenses)
        {
            return Income - totalExpenses;
        }
    }

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double grossIncome = double.Parse(txtGrossIncome.Text);
                double rent = double.Parse(txtRent.Text);

                double totalDeductions = double.Parse(txtTax.Text) + double.Parse(txtUIF.Text) +
                                         double.Parse(txtPension.Text) + double.Parse(txtMedical.Text) +
                                         double.Parse(txtGroceries.Text) + double.Parse(txtUtilities.Text) +
                                         double.Parse(txtTravel.Text) + double.Parse(txtPhone.Text);

                BudgetCalc myBudget = new BudgetCalc();
                myBudget.Income = grossIncome;

                double remainingMoney = myBudget.CalculateAvailableBalance(totalDeductions) - rent;
                double thirdOfIncome = grossIncome / 3;

                if (remainingMoney < 0)
                {
                    lblOutput.Text = "Result: Expenses exceed income!";
                }
                else if (remainingMoney > 2000 && rent < thirdOfIncome)
                {
                    lblOutput.Text = "Result: You qualify for this property.";
                }
                else if (remainingMoney > 0 && rent >= thirdOfIncome)
                {
                    lblOutput.Text = "Result: You qualify, but rent is > 1/3 of income.";
                }
                else
                {
                    lblOutput.Text = "Result: Application declined.";
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Please ensure all fields are filled with numbers.");
            }
        }
    }
}