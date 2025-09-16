using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment4._2
{
    public partial class StudentDatabase : Form
    {
        public StudentDatabase()
        {
            InitializeComponent();
            students = StudentRecords.GetStudentRecordList();
            dataGridView1.DataSource = students;
        }
        List<StudentRecords> students;

        private void addButton_Click(object sender, EventArgs e)
        {
            int studentId;
            if (!int.TryParse(studentIDField.Text, out studentId))
            {
                MessageBox.Show("Invalid Student ID");
                return;
            }
            string studentName = studentNameField.Text;
            double gpa;
            if (!double.TryParse(gpaField.Text, out gpa))
            {
                MessageBox.Show("Invalid GPA Entry");
                return;
            }


            StudentRecords student = new StudentRecords(studentId, studentName, gpa);

            students.Add(student);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = students;

            studentIDField.Text = null;
            studentNameField.Text = null;
            gpaField.Text = null;
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {

                int selectedIndex = dataGridView1.SelectedRows[0].Index;

                StudentRecords itemToDelete = students[selectedIndex];


                DialogResult confirmResult = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {

                    students.Remove(itemToDelete);
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.", "No Row Selected");
            }
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = students;

        }
    }


}

public class StudentRecords
{
    public int StudentId { get; set; }
    public string StudentName { get; set; }
    public double GPA { get; set; }

    public StudentRecords(int studentId, string studentName, double gpa)
    {
        this.StudentId = studentId;
        this.StudentName = studentName;
        this.GPA = gpa;
    }

    public static List<StudentRecords> GetStudentRecordList()
    {
        List<StudentRecords> students = new List<StudentRecords>();
        StudentRecords student = new StudentRecords(1234, "Brian Tennison", 4.0);
        students.Add(student);
        student = new StudentRecords(1235, "Jason Hellum", 4.0);
        students.Add(student);
        return students;
    }
}
