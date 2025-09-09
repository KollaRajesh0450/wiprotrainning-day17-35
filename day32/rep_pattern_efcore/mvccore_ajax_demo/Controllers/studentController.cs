
[HttpPost]
public ActionResult createStudent(Student std)
{
    context.Students.Add(std);
    context.SaveChanges();
    string message = "SUCCESS";
    return Json(new { Message = message, JsonRequestBehavior.AllowGet });
}

public JsonResult getStudent(string id)
{
    List<Student>students = new List<Student>();
    students = context.Students.ToList();
    return Json(students, JsonRequestBehavior.AllowGet);
}