using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LibraryCatalog.Models;

namespace LibraryCatalog
{
    public partial class Form1 : Form
    {
        // Declare the book list[cite: 1]
        private List<Book> bookList;

        public Form1()
        {
            InitializeComponent();

            // --- WIRE UP THE BUTTONS ---
            // This connects your physical screen buttons to your C# methods!
            btnAdd.Click += btnAdd_Click;
            btnClear.Click += btnClear_Click;
            button1.Click += button1_Click; // This is your Remove button
            btnBorrow.Click += btnBorrow_Click;
            btnReturn.Click += btnReturn_Click;
            foreverListBox1.Click += foreverListBox1_SelectedIndexChanged;
            // ---------------------------

            // Initialize the list and add the default placeholder book[cite: 1]
            bookList = new List<Book>();
            bookList.Add(new Book());

            RefreshCatalogList();
        }

        // Helper method to update the ReaLTaiizor ListBox
        // Helper method to update the ReaLTaiizor ListBox
        private void RefreshCatalogList()
        {
            // 1. Create a temporary list to hold the formatted strings
            List<string> displayItems = new List<string>();

            // 2. Loop through your books and add them to the temporary list
            foreach (Book b in bookList)
            {
                displayItems.Add($"{b.Title} - {b.ISBN}");
            }

            // 3. Convert the list to an Array and assign it to the ForeverListBox
            foreverListBox1.Items = displayItems.ToArray();
        }

        // The Add Book Button Logic
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Pulling text from your ReaLTaiizor text boxes
            string isbn = textBoxEdit1.Text.Trim();
            string title = textBoxEdit2.Text.Trim();
            string author = textBoxEdit3.Text.Trim();
            string yearText = textBoxEdit4.Text.Trim();
            string copiesText = textBoxEdit5.Text.Trim();

            // Check required fields[cite: 1]
            if (string.IsNullOrEmpty(isbn) || string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author))
            {
                MessageBox.Show("ISBN, Title, and Author are required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Book newBook;

            // If Year and Copies are blank, use partial constructor[cite: 1]
            if (string.IsNullOrEmpty(yearText) && string.IsNullOrEmpty(copiesText))
            {
                newBook = new Book(isbn, title, author);
            }
            else
            {
                // Validate numbers using int.TryParse[cite: 1]
                int parsedYear, parsedCopies;
                bool isYearValid = int.TryParse(yearText, out parsedYear);
                bool isCopiesValid = int.TryParse(copiesText, out parsedCopies);

                if (!isYearValid || !isCopiesValid)
                {
                    MessageBox.Show("Year and Copies must be valid numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Use full constructor[cite: 1]
                newBook = new Book(isbn, title, author, parsedYear, parsedCopies);
            }

            bookList.Add(newBook);
            RefreshCatalogList();
            btnClear_Click(sender, e); // Auto-clear after adding
        }

        // The Clear Fields Button Logic[cite: 1]
        private void btnClear_Click(object sender, EventArgs e)
        {
            textBoxEdit1.Text = string.Empty;
            textBoxEdit2.Text = string.Empty;
            textBoxEdit3.Text = string.Empty;
            textBoxEdit4.Text = string.Empty;
            textBoxEdit5.Text = string.Empty;
            textBoxEdit1.Focus();
        }

        // The Remove Book Button Logic (Your button is named 'button1')[cite: 1]
        private void button1_Click(object sender, EventArgs e)
        {
            if (foreverListBox1.SelectedIndex >= 0)
            {
                bookList.RemoveAt(foreverListBox1.SelectedIndex);
                RefreshCatalogList();
                txtDetails.Text = string.Empty;
            }
        }

        // The Borrow Button Logic[cite: 1]
        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (foreverListBox1.SelectedIndex >= 0)
            {
                Book selectedBook = bookList[foreverListBox1.SelectedIndex];

                if (!selectedBook.BorrowCopy())
                {
                    MessageBox.Show("No copies are available to borrow.", "Borrow Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txtDetails.Text = selectedBook.GetDetails();
            }
        }

        // The Return Button Logic[cite: 1]
        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (foreverListBox1.SelectedIndex >= 0)
            {
                Book selectedBook = bookList[foreverListBox1.SelectedIndex];
                selectedBook.ReturnCopy();
                txtDetails.Text = selectedBook.GetDetails();
            }
        }

        // The ListBox Selection Logic[cite: 1]
        private void foreverListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (foreverListBox1.SelectedIndex >= 0)
            {
                Book selectedBook = bookList[foreverListBox1.SelectedIndex];
                txtDetails.Text = selectedBook.GetDetails();
            }
            else
            {
                txtDetails.Text = string.Empty;
            }
        }
    }
}