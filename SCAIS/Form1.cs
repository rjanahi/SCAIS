using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //TestEligibility();
            TestProgressionReport();
        }

        public static void TestEligibility()
        {
            EligibilityChecker checker = new EligibilityChecker();

            Course database1 = new Course
            {
                CourseId = 1,
                Title = "Database 1"
            };

            Course database2 = new Course
            {
                CourseId = 2,
                Title = "Database 2"
            };

            // Database 2 requires Database 1.
            List<Course> prerequisites = new List<Course>
                {
                    database1
                };

            List<Course> corequisites = new List<Course>();
            List<int> plannedCourses = new List<int>();

            // Test 1: Student passed Database 1.
            List<int> completedCourses = new List<int> { 1 };

            var result1 = checker.ValidateCourse(
                database2,
                completedCourses,
                prerequisites,
                corequisites,
                plannedCourses
            );

            Console.WriteLine("Test 1: " + result1.IsEligible);
            Console.WriteLine(result1.Warning);

            // Test 2: Student has not passed Database 1.
            completedCourses.Clear();

            var result2 = checker.ValidateCourse(
                database2,
                completedCourses,
                prerequisites,
                corequisites,
                plannedCourses
            );

            Console.WriteLine("Test 2: " + result2.IsEligible);
            Console.WriteLine(result2.Warning);


            Course programmingLab = new Course
            {
                CourseId = 3,
                Title = "Programming Lab"
            };

            List<Course> labCorequisites = new List<Course>
                {
                    programmingLab
                };

            // Test 3: Corequisite selected in the course plan.
            completedCourses.Clear();
            completedCourses.Add(1);

            plannedCourses.Add(3);

            var result3 = checker.ValidateCourse(
                database2,
                completedCourses,
                prerequisites,
                labCorequisites,
                plannedCourses
            );

            Console.WriteLine("Test 3: " + result3.IsEligible);
            Console.WriteLine(result3.Warning);

            // Test 4: Corequisite missing.
            plannedCourses.Clear();

            var result4 = checker.ValidateCourse(
                database2,
                completedCourses,
                prerequisites,
                labCorequisites,
                plannedCourses
            );

            Console.WriteLine("Test 4: " + result4.IsEligible);
            Console.WriteLine(result4.Warning);


            // Test 5: Student already completed the requested course.
            completedCourses.Add(2);

            var result5 = checker.ValidateCourse(
                database2,
                completedCourses,
                prerequisites,
                new List<Course>(),
                plannedCourses
            );

            Console.WriteLine("Test 5: " + result5.IsEligible);
            Console.WriteLine(result5.Warning);


            // Test 6: Course object is null.
            var result6 = checker.ValidateCourse(
                null,
                completedCourses,
                prerequisites,
                new List<Course>(),
                plannedCourses
            );

            Console.WriteLine("Test 6: " + result6.IsEligible);
            Console.WriteLine(result6.Warning);


            // Test 7: Prerequisites list is null.
            var result7 = checker.ValidateCourse(
                database2,
                completedCourses,
                null,
                new List<Course>(),
                plannedCourses
            );

            Console.WriteLine("Test 7: " + result7.IsEligible);
            Console.WriteLine(result7.Warning);
        }


        public static void TestProgressionReport()
        {
            // Create a sample student.
            Student student = new Student
            {
                UserId = 101,
                FullName = "Ahmed Ali"
            };

            // Create sample courses.
            Course database1 = new Course
            {
                CourseId = 1,
                Title = "Database 1",
                CreditHours = 3
            };

            Course programming1 = new Course
            {
                CourseId = 2,
                Title = "Programming 1",
                CreditHours = 3
            };

            Course networking1 = new Course
            {
                CourseId = 3,
                Title = "Networking 1",
                CreditHours = 3
            };

            Course database2 = new Course
            {
                CourseId = 4,
                Title = "Database 2",
                CreditHours = 3
            };

            // Connect the courses to offerings.
            CourseOffering offering1 = new CourseOffering
            {
                m_Course = database1
            };

            CourseOffering offering2 = new CourseOffering
            {
                m_Course = programming1
            };

            CourseOffering offering3 = new CourseOffering
            {
                m_Course = networking1
            };

            CourseOffering offering4 = new CourseOffering
            {
                m_Course = database2
            };

            // Create sample enrollment records.
            List<Enrollment> records = new List<Enrollment>
            {
                new Enrollment
                {
                    StudentId = 101,
                    Grade = "B",
                    Status = "Completed",
                    m_CourseOffering = offering1
                },
                new Enrollment
                {
                    StudentId = 101,
                    Grade = "A",
                    Status = "Completed",
                    m_CourseOffering = offering2
                },
                new Enrollment
                {
                    StudentId = 101,
                    Grade = "F",
                    Status = "Completed",
                    m_CourseOffering = offering3
                },
                new Enrollment
                {
                    StudentId = 101,
                    Status = "InProgress",
                    m_CourseOffering = offering4
                }
            };


            int passedCourses = 0;
            int failedCourses = 0;
            int inProgressCourses = 0;
            int earnedCreditHours = 0;

            HashSet<int> countedCourseIds = new HashSet<int>();

            foreach (Enrollment enrollment in records)
            {
                Course course = enrollment.m_CourseOffering.m_Course;

                if (enrollment.IsPassed())
                {
                    if (countedCourseIds.Add(course.CourseId))
                    {
                        passedCourses++;
                        earnedCreditHours += course.CreditHours;
                    }
                }
                else if (enrollment.Status == "InProgress")
                {
                    inProgressCourses++;
                }
                else if (enrollment.Status == "Completed")
                {
                    failedCourses++;
                }
            }

            Console.WriteLine("Student Progression Report");
            Console.WriteLine("Student: " + student.FullName);
            Console.WriteLine("Student ID: " + student.UserId);
            Console.WriteLine("Passed Courses: " + passedCourses);
            Console.WriteLine("Failed Courses: " + failedCourses);
            Console.WriteLine("In-Progress Courses: " + inProgressCourses);
            Console.WriteLine("Earned Credit Hours: " + earnedCreditHours);

        }


    }
}
