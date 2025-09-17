const API = "Handler1.ashx";

// Generic API caller
async function api(action, data = {}) {
    const res = await fetch(API, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ action, ...data })
    });
    return res.json();
}

/* ========== STUDENTS ========== */
async function loadStudents() {
    const data = await api("getStudents");
    const tbody = document.querySelector("#studentTable tbody");
    tbody.innerHTML = "";
    data.forEach(s => {
        tbody.innerHTML += `
      <tr>
        <td>${s.student_id}</td>
        <td>${s.rollno}</td>
        <td>${s.name}</td>
        <td>${s.grade || ""}</td>
        <td>
          <button class="btn btn-sm btn-warning" onclick="editStudent(${s.student_id},'${s.rollno}','${s.name}','${s.grade || ""}')">Edit</button>
          <button class="btn btn-sm btn-danger" onclick="deleteStudent(${s.student_id})">Delete</button>
        </td>
      </tr>`;
    });
    loadAssignFormOptions();
}

document.querySelector("#studentForm").onsubmit = async e => {
    e.preventDefault();
    const data = Object.fromEntries(new FormData(e.target).entries());
    const action = data.student_id ? "editStudent" : "addStudent";
    const res = await api(action, data);
    if (res.success) { e.target.reset(); loadStudents(); }
    else alert(res.error);
};

function editStudent(id, rollno, name, grade) {
    const f = document.querySelector("#studentForm");
    f.student_id.value = id;
    f.rollno.value = rollno;
    f.name.value = name;
    f.grade.value = grade;
}

async function deleteStudent(id) {
    if (!confirm("Delete student?")) return;
    const res = await api("deleteStudent", { student_id: id });
    if (res.success) loadStudents(); else alert(res.error);
}

/* ========== COURSES ========== */
async function loadCourses() {
    const data = await api("getCourses");
    const tbody = document.querySelector("#courseTable tbody");
    tbody.innerHTML = "";
    data.forEach(c => {
        tbody.innerHTML += `
      <tr>
        <td>${c.course_id}</td>
        <td>${c.course_code}</td>
        <td>${c.course_name}</td>
        <td>${c.credits}</td>
        <td>
          <button class="btn btn-sm btn-warning" onclick="editCourse(${c.course_id},'${c.course_code}','${c.course_name}',${c.credits})">Edit</button>
          <button class="btn btn-sm btn-danger" onclick="deleteCourse(${c.course_id})">Delete</button>
        </td>
      </tr>`;
    });
    loadAssignFormOptions();
}

document.querySelector("#courseForm").onsubmit = async e => {
    e.preventDefault();
    const data = Object.fromEntries(new FormData(e.target).entries());
    const action = data.course_id ? "editCourse" : "addCourse";
    const res = await api(action, data);
    if (res.success) { e.target.reset(); loadCourses(); }
    else alert(res.error);
};

function editCourse(id, code, name, credits) {
    const f = document.querySelector("#courseForm");
    f.course_id.value = id;
    f.course_code.value = code;
    f.course_name.value = name;
    f.credits.value = credits;
}

async function deleteCourse(id) {
    if (!confirm("Delete course?")) return;
    const res = await api("deleteCourse", { course_id: id });
    if (res.success) { loadCourses(); loadAssignments(); }
    else alert(res.error);
}

/* ========== ASSIGNMENTS ========== */
async function loadAssignments() {
    const data = await api("getAssignments");
    const tbody = document.querySelector("#assignTable tbody");
    tbody.innerHTML = "";
    data.forEach(a => {
        tbody.innerHTML += `
      <tr>
        <td>${a.student_name}</td>
        <td>${a.course_name}</td>
        <td>
          <button class="btn btn-sm btn-danger" onclick="deleteAssignment(${a.student_id},${a.course_id})">Remove</button>
        </td>
      </tr>`;
    });
}

document.querySelector("#assignForm").onsubmit = async e => {
    e.preventDefault();
    const data = Object.fromEntries(new FormData(e.target).entries());
    const res = await api("assignCourse", data);
    if (res.success) { e.target.reset(); loadAssignments(); }
    else alert(res.error);
};

async function deleteAssignment(sid, cid) {
    if (!confirm("Unassign course?")) return;
    const res = await api("deleteAssignment", { student_id: sid, course_id: cid });
    if (res.success) loadAssignments(); else alert(res.error);
}

/* ========== SELECT BOX OPTIONS ========== */
async function loadAssignFormOptions() {
    const students = await api("getStudents");
    const courses = await api("getCourses");
    const sSel = document.querySelector("#assignForm select[name=student_id]");
    const cSel = document.querySelector("#assignForm select[name=course_id]");
    sSel.innerHTML = students.map(s => `<option value="${s.student_id}">${s.name}</option>`).join("");
    cSel.innerHTML = courses.map(c => `<option value="${c.course_id}">${c.course_name}</option>`).join("");
}

/* INITIAL LOAD */
loadStudents();
loadCourses();
loadAssignments();
