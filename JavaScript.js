const api = "Handler1.ashx";

async function fetchData(action, params = {}) {
    params.action = action;
    const res = await fetch(api + "?" + new URLSearchParams(params));
    return res.json();
}

function refreshStudents() {
    fetchData("getStudents").then(data => {
        const tbody = document.querySelector("#studentsTable tbody");
        tbody.innerHTML = "";
        data.forEach(s => {
            tbody.innerHTML += `
        <tr>
          <td>${s.student_id}</td>
          <td>${s.rollno}</td>
          <td>${s.name}</td>
          <td>${s.grade}</td>
          <td>
            <button class="btn btn-sm btn-warning" onclick="editStudent(${s.student_id},'${s.rollno}','${s.name}','${s.grade}')">Edit</button>
            <button class="btn btn-sm btn-danger" onclick="deleteStudent(${s.student_id})">Delete</button>
          </td>
        </tr>`;
        });
    });
}

function refreshCourses() {
    fetchData("getCourses").then(data => {
        const tbody = document.querySelector("#coursesTable tbody");
        tbody.innerHTML = "";
        data.forEach(c => {
            tbody.innerHTML += `
        <tr>
          <td>${c.course_id}</td>
          <td>${c.course_code}</td>
          <td>${c.course_name}</td>
          <td>${c.credits}</td>
          <td>
            <button class="btn btn-sm btn-warning" onclick="editCourse(${c.course_id},'${c.course_code}','${c.course_name}','${c.credits}')">Edit</button>
            <button class="btn btn-sm btn-danger" onclick="deleteCourse(${c.course_id})">Delete</button>
          </td>
        </tr>`;
        });
    });
}

function refreshAssignments() {
    fetchData("getAssignments").then(data => {
        const tbody = document.querySelector("#assignmentsTable tbody");
        tbody.innerHTML = "";
        data.forEach(a => {
            tbody.innerHTML += `
        <tr>
          <td>${a.id}</td>
          <td>${a.student_name}</td>
          <td>${a.course_name}</td>
          <td>
            <button class="btn btn-sm btn-danger" onclick="deleteAssignment(${a.id})">Unassign</button>
          </td>
        </tr>`;
        });
    });
}

// ---- Students ----
function showStudentForm() {
    document.getElementById("formTitle").innerText = "Add Student";
    document.getElementById("formBody").innerHTML = `
    <input class="form-control mb-2" name="rollno" placeholder="Roll No">
    <input class="form-control mb-2" name="name" placeholder="Name">
    <input class="form-control mb-2" name="grade" placeholder="Grade">`;
    document.getElementById("formSaveBtn").onclick = async () => {
        const form = new FormData(document.querySelector("#formBody"));
        await fetchData("addStudent", Object.fromEntries(form));
        refreshStudents();
        bootstrap.Modal.getInstance(document.getElementById("formModal")).hide();
    };
    new bootstrap.Modal(document.getElementById("formModal")).show();
}

function editStudent(id, rollno, name, grade) {
    document.getElementById("formTitle").innerText = "Edit Student";
    document.getElementById("formBody").innerHTML = `
    <input type="hidden" name="student_id" value="${id}">
    <input class="form-control mb-2" name="rollno" value="${rollno}">
    <input class="form-control mb-2" name="name" value="${name}">
    <input class="form-control mb-2" name="grade" value="${grade}">`;
    document.getElementById("formSaveBtn").onclick = async () => {
        const form = new FormData(document.querySelector("#formBody"));
        await fetchData("editStudent", Object.fromEntries(form));
        refreshStudents();
        bootstrap.Modal.getInstance(document.getElementById("formModal")).hide();
    };
    new bootstrap.Modal(document.getElementById("formModal")).show();
}

function deleteStudent(id) {
    fetchData("deleteStudent", { student_id: id }).then(refreshStudents);
}

// ---- Courses ----
function showCourseForm() {
    document.getElementById("formTitle").innerText = "Add Course";
    document.getElementById("formBody").innerHTML = `
    <input class="form-control mb-2" name="course_code" placeholder="Code">
    <input class="form-control mb-2" name="course_name" placeholder="Name">
    <input class="form-control mb-2" name="credits" placeholder="Credits">`;
    document.getElementById("formSaveBtn").onclick = async () => {
        const form = new FormData(document.querySelector("#formBody"));
        await fetchData("addCourse", Object.fromEntries(form));
        refreshCourses();
        bootstrap.Modal.getInstance(document.getElementById("formModal")).hide();
    };
    new bootstrap.Modal(document.getElementById("formModal")).show();
}

function editCourse(id, code, name, credits) {
    document.getElementById("formTitle").innerText = "Edit Course";
    document.getElementById("formBody").innerHTML = `
    <input type="hidden" name="course_id" value="${id}">
    <input class="form-control mb-2" name="course_code" value="${code}">
    <input class="form-control mb-2" name="course_name" value="${name}">
    <input class="form-control mb-2" name="credits" value="${credits}">`;
    document.getElementById("formSaveBtn").onclick = async () => {
        const form = new FormData(document.querySelector("#formBody"));
        await fetchData("editCourse", Object.fromEntries(form));
        refreshCourses();
        bootstrap.Modal.getInstance(document.getElementById("formModal")).hide();
    };
    new bootstrap.Modal(document.getElementById("formModal")).show();
}

function deleteCourse(id) {
    fetchData("deleteCourse", { course_id: id }).then(refreshCourses);
}

// ---- Assignments ----
function showAssignForm() {
    Promise.all([fetchData("getStudents"), fetchData("getCourses")]).then(([students, courses]) => {
        document.getElementById("formTitle").innerText = "Assign Course";
        document.getElementById("formBody").innerHTML = `
      <select class="form-control mb-2" name="student_id">
        ${students.map(s => `<option value="${s.student_id}">${s.name}</option>`).join("")}
      </select>
      <select class="form-control mb-2" name="course_id">
        ${courses.map(c => `<option value="${c.course_id}">${c.course_name}</option>`).join("")}
      </select>`;
        document.getElementById("formSaveBtn").onclick = async () => {
            const form = new FormData(document.querySelector("#formBody"));
            await fetchData("assignCourse", Object.fromEntries(form));
            refreshAssignments();
            bootstrap.Modal.getInstance(document.getElementById("formModal")).hide();
        };
        new bootstrap.Modal(document.getElementById("formModal")).show();
    });
}

function deleteAssignment(id) {
    fetchData("deleteAssignment", { id }).then(refreshAssignments);
}

// Initial load
refreshStudents();
refreshCourses();
refreshAssignments();
