using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
using QuanlydiemProject.Models;

namespace QuanlydiemProject
{
    /// <summary>
    /// Interaction logic for ViewDetailCourse.xaml
    /// </summary>
    public partial class ViewDetailCourse : Window, INotifyPropertyChanged
    {


        QldContext context = new QldContext();
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<User> _data;

        public ObservableCollection<User> users
        {
            get { return _data; }
            set
            {
                _data = value;
                OnPropertyChanged();
            }
        }

        public int courseid;
        public int teacherid;
        public Course course { get; set; }
        public ViewDetailCourse(int courseid, int teacherid)
        {
            InitializeComponent();
            this.DataContext = this;

            var students = from c in context.Courses
                           join l in context.Lops on c.IdLop equals l.Id
                           join tl in context.ThuocLops on l.Id equals tl.IdLop
                           join u in context.Users on tl.UserId equals u.UserId
                           where c.Id == courseid
                           select u;

            var listStudent = students.Include(x => x.Role).ToList();
            _data = new ObservableCollection<User>(listStudent);
            users = _data;
            course = context.Courses.Where(x => x.Id == courseid).Include(c => c.IdLopNavigation).SingleOrDefault();
            this.teacherid = teacherid;
            this.courseid = courseid;
            @class.Text = context.Courses.Where(c => c.Id == courseid).Include(c => c.IdLopNavigation).Select(c => c.IdLopNavigation.TenLop).SingleOrDefault();
        }

        public int UserId;

        public void selectStudent(object sender, RoutedEventArgs e)
        {
            var select = (User)(sender as ListView).SelectedItem;
            var mark = context.Marks.Where(c => c.CourseId == this.courseid && c.UserId == select.UserId).SingleOrDefault();

            UserId = select.UserId;
            studentname.Text = select.FullName;
            code.Text = select.Mssv;
            @class.Text = course.IdLopNavigation.TenLop;

            if (mark != null)
            {
                pt1.Text = mark.Pt1.ToString();
                pt2.Text = mark.Pt2.ToString();
                pt3.Text = mark.Pt3.ToString();
                final.Text = mark.Fe.ToString();
            }
            else
            {
                pt1.Text = "";
                pt2.Text = "";
                pt3.Text = "";
                final.Text = "";
            }

        }

        //private int teacherId;
        public void back(object sender, RoutedEventArgs e)
        {
            ViewCourse viewcourse = new ViewCourse(this.teacherid);
            viewcourse.Show();
            this.Close();
        }

        public void save(object sender, RoutedEventArgs e)
        {
            // Hàm kiểm tra
            bool ValidateScore(string text, out double value)
            {
                if (!double.TryParse(text, out value))
                {
                    MessageBox.Show("Points must be numbers!");
                    return false;
                }
                if (value < 0 || value > 10)
                {
                    MessageBox.Show("Score must be between 0 and 10!");
                    return false;
                }
                return true;
            }

            // Lấy và kiểm tra từng textbox
            if (!ValidateScore(pt1.Text, out double pt1Val)) return;
            if (!ValidateScore(pt2.Text, out double pt2Val)) return;
            if (!ValidateScore(pt3.Text, out double pt3Val)) return;
            if (!ValidateScore(final.Text, out double feVal)) return;

            // Nếu tới đây là hợp lệ hết
            var mark = context.Marks
                .Where(c => c.UserId == this.UserId && c.CourseId == this.courseid)
                .SingleOrDefault();

            if (mark != null)
            {
                mark.Pt1 = pt1Val;
                mark.Pt2 = pt2Val;
                mark.Pt3 = pt3Val;
                mark.Fe = feVal;
                context.Entry(mark).State = EntityState.Modified;
                int i = context.SaveChanges();
                if (i > 0)
                {
                    MessageBox.Show("Update successfully !!!");
                }
            }
            else
            {
                mark = new Mark
                {
                    UserId = this.UserId,
                    CourseId = this.courseid,
                    Pt1 = pt1Val,
                    Pt2 = pt2Val,
                    Pt3 = pt3Val,
                    Fe = feVal
                };
                context.Add(mark);
                int i = context.SaveChanges();
                if (i > 0)
                {
                    MessageBox.Show("Insert successfully !!!");
                }
            }
        }



        public void exit(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
