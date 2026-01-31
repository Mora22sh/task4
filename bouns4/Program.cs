namespace bouns4
{
    
    
        public class Student
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public int StudentId { get; set; }
            List<string> courses = new List<string>();
            public Student(string name, int age, int StudentId)
            {
                Name = name;
                Age = age;
                this.StudentId = StudentId;
            }

            public void EnrollCourse(string courseName)
            {
                courses.Add(courseName);
            }
            public string PrintDetails()
            {
                return $"Name: {Name}, Age: {Age}, StudentId: {StudentId}, Courses: {string.Join(", ", courses)}";
            }
        }
        public class Instructor
        {
            public string Name { get; set; }
            public string Specialization { get; set; }
            public int InstructorId { get; set; }

            public Instructor(string name, string Specialization, int InstructorId)
            {
                Name = name;
                this.Specialization = Specialization;
                this.InstructorId = InstructorId;
            }

            public string PrintDetails()
            {
                return $"Name: {Name}, Specialization: {Specialization}, InstructorId: {InstructorId}";
            }



        }
        public class Course
        {
            public int CourseId { get; set; }
            public string Title { get; set; }
            public Instructor Instructor { get; set; }
            public Course(int courseId, string title, Instructor instructor)
            {
                CourseId = courseId;
                Title = title;
                Instructor = instructor;
            }
            public string PrintDetails()
            {
                return $"CourseId: {CourseId}, Title: {Title}, Instructor: {Instructor.Name}";
            }
        }
        public class StudentManager    //school
        {
            public List<Student> students = new List<Student>();
            public List<Course> courses = new List<Course>();
            public List<Instructor> instructors = new List<Instructor>();
            public void AddStudent(Student student)
            {
                students.Add(student);
            }
            public void AddCourse(Course course)
            {
                courses.Add(course);
            }
            public void AddInstructor(Instructor instructor)
            {
                instructors.Add(instructor);
            }
            public string FindStudentById(int studentId)
            {
                var student = students.FirstOrDefault(s => s.StudentId == studentId);
                return student != null ? student.PrintDetails() : "Student not found";
            }
            public string FindCourseById(int courseId)
            {
                var course = courses.FirstOrDefault(c => c.CourseId == courseId);
                return course != null ? course.PrintDetails() : "Course not found";
            }
            public string FindInstructorById(int instructorId)
            {
                var instructor = instructors.FirstOrDefault(i => i.InstructorId == instructorId);
                return instructor != null ? instructor.PrintDetails() : "Instructor not found";
            }
            public void EnrollStudentInCourse(int studentId, int courseId)
            {
                var student = students.FirstOrDefault(s => s.StudentId == studentId);
                var course = courses.FirstOrDefault(c => c.CourseId == courseId);
                if (student != null && course != null)
                {
                    student.EnrollCourse(course.Title);
                }
            }
        }


        internal class Program
        {
            static void Main(string[] args)
            {
                StudentManager mySchool = new StudentManager();
                bool exit = false;

                while (!exit)
                {
                    Console.WriteLine(" Menu Opation: ");

                    Console.WriteLine("1. Add Student");
                    Console.WriteLine("2. Add Instructor");
                    Console.WriteLine("3. Add Course");
                    Console.WriteLine("4. Enroll students in course");
                    Console.WriteLine("5. Show all students");
                    Console.WriteLine("6. Show all courses");
                    Console.WriteLine("7. Show all instructors");
                    Console.WriteLine("8. Find student by id");
                    Console.WriteLine("9. Find course by id");
                    Console.WriteLine("10. Exit");

                    Console.WriteLine("  Enter your choice:");

                    int x = Convert.ToInt32(Console.ReadLine());


                    switch (x)
                    {
                        case 1:
                            Console.Write("ID: ");
                            int sid = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Name: ");
                            string sname = Console.ReadLine();
                            Console.Write("Age: ");
                            int age = Convert.ToInt32(Console.ReadLine());

                            mySchool.AddStudent(new Student(sname, age, sid));
                            Console.WriteLine("Student added.");
                            break;

                        case 2:
                            Console.Write("ID: ");
                            int iid = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Name: ");
                            string iname = Console.ReadLine();
                            Console.Write("Specialization: ");
                            string spec = Console.ReadLine();

                            mySchool.AddInstructor(new Instructor(iname, spec, iid));
                            Console.WriteLine("Instructor added.");
                            break;

                        case 3:
                            Console.Write("Course ID: ");
                            int cid = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Title: ");
                            string title = Console.ReadLine();
                            Console.Write("Instructor ID: ");
                            int instId = Convert.ToInt32(Console.ReadLine());

                            string instCheck = mySchool.FindInstructorById(instId);
                            if (instCheck != "Instructor not found")
                            {
                                Instructor inst = new Instructor("Unknown", "Unknown", instId);
                                mySchool.AddCourse(new Course(cid, title, inst));
                                Console.WriteLine("Course added.");
                            }
                            else
                            {
                                Console.WriteLine("Instructor not found.");
                            }
                            break;

                        case 4:
                            Console.Write("Student ID: ");
                            int stId = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Course ID: ");
                            int coId = Convert.ToInt32(Console.ReadLine());

                            mySchool.EnrollStudentInCourse(stId, coId);
                            Console.WriteLine("Enrollment done (if IDs are correct).");
                            break;

                        case 5:
                            for (int i = 0; i < mySchool.students.Count; i++)
                            {
                                mySchool.students[i].PrintDetails();
                            }
                            break;
                        case 6:
                            for (int i = 0; i < mySchool.courses.Count; i++)
                            {
                                mySchool.courses[i].PrintDetails();
                            }
                            break;
                        case 7:
                            for (int i = 0; i < mySchool.instructors.Count; i++)
                            {
                                mySchool.instructors[i].PrintDetails();
                            }
                            break;

                        case 8:
                            Console.Write("Student ID: ");
                            int fsid = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine(mySchool.FindStudentById(fsid));
                            break;

                        case 9:
                            Console.Write("Course ID: ");
                            int fcid = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine(mySchool.FindCourseById(fcid));
                            break;

                        case 10:
                            exit = true;
                            break;

                        default:
                            Console.WriteLine("Unknown selection, please try again");
                            break;
                    }
                }
            }
        }
    }

