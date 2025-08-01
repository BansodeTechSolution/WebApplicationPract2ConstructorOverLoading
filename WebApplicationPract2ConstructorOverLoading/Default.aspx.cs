using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationPract2ConstructorOverLoading
{
    public partial class Default:System.Web.UI.Page
    {
        protected void Page_Load(object sender,EventArgs e)
        {

        }

        protected void btnGenerate_Click(object sender,EventArgs e)
        {
            string name=txtName.Text;
            string age = txtAge.Text;

            Student student;

            if(string.IsNullOrEmpty(name) && string.IsNullOrEmpty(age))
            {
                // Use default constructor
                student = new Student();
            }
            else if(!string.IsNullOrEmpty(name) && string.IsNullOrEmpty(age))
            {
                // Use constructor with name only
                student = new Student(name);
            }
            else if(!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(age))
            {
                // Use constructor with name and age
                int parsedAge;
                if(int.TryParse(age,out parsedAge))
                {
                    student = new Student(name,parsedAge);
                }
                else
                {
                    lblResult.Text="Invalid age input.";
                    return;
                }
            }
            else
            {
                lblResult.Text="Please enter at least a name or age.";
                return;
            }

            lblResult.Text = "Student Info" + student.GetInfo();
        }
    }
}