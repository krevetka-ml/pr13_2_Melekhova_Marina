using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace pr13_2_Melekhova_Marina
{
    public partial class Form1 : Form
    {
        private DataGridViewColumn dataGridViewColumn1 = null;
        private DataGridViewColumn dataGridViewColumn2 = null;
        private DataGridViewColumn dataGridViewColumn3 = null;
        private DataGridViewColumn dataGridViewColumn4 = null;
        private DataGridViewColumn dataGridViewColumn5 = null;
        private IList<Student> studentList = new List<Student>();

        public Form1()
        {
            InitializeComponent();
            initDataGridView();
        }
        private void initDataGridView()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Add(GetDataGridViewColumn1());
            dataGridView1.Columns.Add(GetDataGridViewColumn2());
            dataGridView1.Columns.Add(GetDataGridViewColumn3());
            dataGridView1.Columns.Add(GetDataGridViewColumn4());
            dataGridView1.Columns.Add(GetDataGridViewColumn5());
            dataGridView1.AutoResizeColumns();
        }
        private DataGridViewColumn GetDataGridViewColumn1()
        {
            if (dataGridViewColumn1 == null)
            {
                dataGridViewColumn1 = new DataGridViewTextBoxColumn();
                dataGridViewColumn1.Name = "";
                dataGridViewColumn1.HeaderText = "Имя";
                dataGridViewColumn1.ValueType = typeof(string);
                dataGridViewColumn1.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn1;
        }
        private DataGridViewColumn GetDataGridViewColumn2()
        {
            if (dataGridViewColumn2 == null)
            {
                dataGridViewColumn2 = new DataGridViewTextBoxColumn();
                dataGridViewColumn2.Name = "";
                dataGridViewColumn2.HeaderText = "Фамилия";
                dataGridViewColumn2.ValueType = typeof(string);
                dataGridViewColumn2.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn2;
        }
        private DataGridViewColumn GetDataGridViewColumn3()
        {
            if (dataGridViewColumn3 == null)
            {
                dataGridViewColumn3 = new DataGridViewTextBoxColumn();
                dataGridViewColumn3.Name = "";
                dataGridViewColumn3.HeaderText = "Зачетка";
                dataGridViewColumn3.ValueType = typeof(string);
                dataGridViewColumn3.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn3;
        }
        private DataGridViewColumn GetDataGridViewColumn4()
        {
            if (dataGridViewColumn4 == null)
            {
                dataGridViewColumn4 = new DataGridViewTextBoxColumn();
                dataGridViewColumn4.Name = "";
                dataGridViewColumn4.HeaderText = "Группа";
                dataGridViewColumn4.ValueType = typeof(string);
                dataGridViewColumn4.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn4;
        }
        private DataGridViewColumn GetDataGridViewColumn5()
        {
            if (dataGridViewColumn5 == null)
            {
                dataGridViewColumn5 = new DataGridViewTextBoxColumn();
                dataGridViewColumn5.Name = "";
                dataGridViewColumn5.HeaderText = "Курс";
                dataGridViewColumn5.ValueType = typeof(int);
                dataGridViewColumn5.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn5;
        }
        private void AddStudent(string name, string surname, string recordBookNumber,
                        string group, int course)
        {
            Student student = new Student(name, surname, recordBookNumber, group, course);
            studentList.Add(student);
            ShowListInGrid();
        }
        private void DeleteStudent(int elementIndex)
        {
            if (elementIndex >= 0 && elementIndex < studentList.Count)
            {
                studentList.RemoveAt(elementIndex);
                ShowListInGrid();
            }
        }
        private void EditStudent(int elementIndex, string name, string surname,
                        string recordBookNumber, string group, int course)
        {
            if (elementIndex >= 0 && elementIndex < studentList.Count)
            {
                Student student = studentList[elementIndex];
                student.SetName(name);
                student.SetSurname(surname);
                student.SetRecordBookNumber(recordBookNumber);
                student.SetGroup(group);
                student.SetCourse(course);
                ShowListInGrid();
            }
        }
        private bool IsStudentUnique(string recordBookNumber)
        {
            foreach (Student s in studentList)
            {
                if (s.GetRecordBookNumber() == recordBookNumber)
                {
                    return false;
                }
            }
            return true;
        }
        private void ShowListInGrid()
        {
            dataGridView1.Rows.Clear();

            foreach (Student s in studentList)
            {
                DataGridViewRow row = new DataGridViewRow();

                DataGridViewTextBoxCell cell1 = new DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell2 = new DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell3 = new DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell4 = new DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell5 = new DataGridViewTextBoxCell();

                cell1.ValueType = typeof(string);
                cell1.Value = s.GetName();

                cell2.ValueType = typeof(string);
                cell2.Value = s.GetSurname();

                cell3.ValueType = typeof(string);
                cell3.Value = s.GetRecordBookNumber();

                cell4.ValueType = typeof(string);
                cell4.Value = s.GetGroup();

                cell5.ValueType = typeof(int);
                cell5.Value = s.GetCourse();

                row.Cells.Add(cell1);
                row.Cells.Add(cell2);
                row.Cells.Add(cell3);
                row.Cells.Add(cell4);
                row.Cells.Add(cell5);

                dataGridView1.Rows.Add(row);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string surname = textBox2.Text.Trim();
            string recordBook = textBox3.Text.Trim();
            string group = textBox4.Text.Trim();
            int course = (int)numericUpDown1.Value;
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname) ||
        string.IsNullOrEmpty(recordBook) || string.IsNullOrEmpty(group) || course == 0)
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname) ||
        string.IsNullOrEmpty(recordBook) || string.IsNullOrEmpty(group) || course == 0)
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!IsStudentUnique(recordBook))
            {
                MessageBox.Show("Студент с таким номером зачетки уже существует",
                               "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AddStudent(name, surname, recordBook, group, course);

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            numericUpDown1.Value = 1;
        }
        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedCells.Count > 0)
            {
                int selectedRow = dataGridView1.SelectedCells[0].RowIndex;

                DialogResult dr = MessageBox.Show("Удалить студента?", "Подтверждение",
                                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    try
                    {
                        DeleteStudent(selectedRow);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }
        private int editingIndex = -1;

        private void addButton_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string surname = textBox2.Text.Trim();
            string recordBook = textBox3.Text.Trim();
            string group = textBox4.Text.Trim();
            int course = (int)numericUpDown1.Value;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname) ||
                string.IsNullOrEmpty(recordBook) || string.IsNullOrEmpty(group) || course == 0)
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (editingIndex == -1)
            {
                if (!IsStudentUnique(recordBook))
                {
                    MessageBox.Show("Студент с таким номером зачетки уже существует",
                                   "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                AddStudent(name, surname, recordBook, group, course);
            }
            else
            {
                if (studentList[editingIndex].GetRecordBookNumber() != recordBook && !IsStudentUnique(recordBook))
                {
                    MessageBox.Show("Студент с таким номером зачетки уже существует",
                                   "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                EditStudent(editingIndex, name, surname, recordBook, group, course);
                editingIndex = -1;
                button1.Text = "Добавить";
            }
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            numericUpDown1.Value = 1;
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    MessageBox.Show("Выберите строку с данными, а не заголовок",
                                   "Предупреждение",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Warning);
                    return;
                }
                if (studentList == null || studentList.Count == 0)
                {
                    MessageBox.Show("Список студентов пуст! Сначала добавьте студентов",
                                   "Предупреждение",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Warning);
                    return;
                }

                if (e.RowIndex >= studentList.Count)
                {
                    MessageBox.Show("Ошибка: выбран несуществующий студент!",
                                   "Ошибка",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Error);
                    return;
                }

                Student selectedStudent = studentList[e.RowIndex];
                if (selectedStudent == null)
                {
                    MessageBox.Show("Ошибка: данные студента повреждены",
                                   "Ошибка",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Error);
                    return;
                }
                if (textBox1 == null || textBox2 == null || textBox3 == null ||
                    textBox4 == null || numericUpDown1 == null || button1 == null)
                {
                    MessageBox.Show("Ошибка инициализации формы",
                                   "Ошибка",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Error);
                    return;
                }
                editingIndex = e.RowIndex;
                textBox1.Text = selectedStudent.GetName() ?? "";
                textBox2.Text = selectedStudent.GetSurname() ?? "";
                textBox3.Text = selectedStudent.GetRecordBookNumber() ?? "";
                textBox4.Text = selectedStudent.GetGroup() ?? "";
                int course = selectedStudent.GetCourse();
                if (course >= numericUpDown1.Minimum && course <= numericUpDown1.Maximum)
                {
                    numericUpDown1.Value = course;
                }
                else
                {
                    numericUpDown1.Value = numericUpDown1.Minimum;
                }

                button1.Text = "Изменить";
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Ошибка: выбран несуществующий индекс строки",
                               "Ошибка",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
            catch (NullReferenceException)
            {
                MessageBox.Show("Ошибка: некоторые данные отсутствуют",
                               "Ошибка",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка: {ex.Message}",
                               "Ошибка",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

    }
}
