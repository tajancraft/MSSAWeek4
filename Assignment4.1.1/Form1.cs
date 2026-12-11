//Design a personal phone /address book using Dictionary collection.
//Write a person class to store details of person like :
//FirstName , LastName, Mobile Phone , Work Phone and Address.

//Provide a grid to display all, add more, delete ( with confirmation message) and search by name.

//Search should show details of person searched. You may use the key as name of person.

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Text;
using System.Net;

namespace Assignment4._1._1
{

    public partial class Form1 : Form
    {
        Dictionary<string, Person> phonebook = new Dictionary<string, Person>(StringComparer.OrdinalIgnoreCase)
        {
            { "John Doe", new Person("John", "Doe", "123-456-7890", "098-765-4321", "123 Main St") },
            { "Jane Smith", new Person("Jane", "Smith", "555-555-5555", "444-444-4444", "456 Elm St") }
        };

        public Form1()
        {
            InitializeComponent();
            dataGridView1.CellClick += dataGridView1_CellClick;

            RefreshGrid();

        }
        private void RefreshGrid()
        {
            var sorted = phonebook.Values
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToList();

            dataGridView1.DataSource = new BindingList<Person>(sorted);
            dataGridView1.ClearSelection();
        }

        private void ClearFields()
        {
            firstName.Clear();
            lastName.Clear();
            mobilePhone.Clear();
            workPhone.Clear();
            address.Clear();
        }
        
        public void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            string fName = firstName.Text.Trim();
            string lName = lastName.Text.Trim();
            string name = $"{fName} {lName}";

            if (string.IsNullOrEmpty(fName) || string.IsNullOrEmpty(lName))
            {
                MessageBox.Show("First Name and Last Name are required.");
                return;
            }

            if (phonebook.ContainsKey(name))
            {
                MessageBox.Show($"\"{name}\" already exists.");
                return;
            }

            phonebook[name] = new Person(fName, lName,
                mobilePhone.Text.Trim(), workPhone.Text.Trim(), address.Text.Trim());

            RefreshGrid();    
            ClearFields();

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchName = CurrentName();

            if (phonebook.TryGetValue(searchName, out Person? person))
            {
                
                mobilePhone.Text = person.MobilePhone;
                workPhone.Text = person.WorkPhone;
                address.Text = person.Address;

                // Also highlight them in the grid
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.DataBoundItem == person)
                    {
                        dataGridView1.ClearSelection();
                        row.Selected = true;
                        dataGridView1.CurrentCell = row.Cells[0];
                        break;
                    }
                }

            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            string nameToDelete = $"{firstName.Text.Trim()} {lastName.Text.Trim()}";

            if (!phonebook.ContainsKey(nameToDelete))
            {
                MessageBox.Show("Person not found.");
                return;
            }

            var answer = MessageBox.Show($"Are you sure you want to delete \"{nameToDelete}\"?",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                phonebook.Remove(nameToDelete);
                RefreshGrid();   
                ClearFields();
            }
        }
        
        private string CurrentName() => $"{firstName.Text.Trim()} {lastName.Text.Trim()}";

        private void dataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].DataBoundItem is Person p)
            {
                firstName.Text = p.FirstName;
                lastName.Text = p.LastName;
                mobilePhone.Text = p.MobilePhone;
                workPhone.Text = p.WorkPhone;
                address.Text = p.Address;
            }
        }
    }
}
