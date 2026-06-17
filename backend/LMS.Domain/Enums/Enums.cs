namespace LMS.Domain.Enums;

public enum UserRole { Student, Instructor, Admin, Manager }
public enum OAuthProvider { Google, Microsoft }
public enum MemberRole { Member, Leader }
public enum EnrollmentStatus { Active, Completed, Cancelled }
public enum CourseStatus { Draft, Published }
public enum CourseLevel { Beginner, Intermediate, Advanced }
public enum LessonType { Video, Quiz, Document }
public enum QuestionType { SingleChoice, MultipleChoice }
public enum OrderStatus { Pending, Paid, Refunded }
public enum LiveSessionStatus { Scheduled, Live, Completed, Cancelled }

/// <summary>Content/resource format for lessons and shared resource files.</summary>
public enum ResourceType { Video, PDF, Slides, SCORM, xAPI, Image, Article, Other }
