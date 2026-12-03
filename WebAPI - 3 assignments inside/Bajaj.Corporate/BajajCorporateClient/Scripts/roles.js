
const apiUrl = "https://localhost:7139/api/roles";

async function loadRoles() {
  const tableBody = document.getElementById("rolesTable");
  const status = document.getElementById("status");

  try {
    const response = await fetch(apiUrl);

    if (!response.ok) {
      throw new Error(`Request failed with status ${response.status}`);
    }

    const roles = await response.json();

    if (!Array.isArray(roles)) {
      throw new Error("The API response was not a list of roles.");
    }

    tableBody.replaceChildren();

    if (roles.length === 0) {
      status.textContent = "No roles were found.";
      return;
    }

    for (const role of roles) {
      const row = document.createElement("tr");

      for (const value of [role.roleId, role.roleName, role.description]) {
        const cell = document.createElement("td");
        cell.textContent = value ?? "";
        row.appendChild(cell);
      }

      tableBody.appendChild(row);
    }

    status.textContent = `Loaded ${roles.length} roles.`;
  } catch (error) {
    console.error("Could not load roles:", error);
    status.textContent =
      "Could not load roles. Check that the API is running and see the browser console for details.";
  }
}

document.addEventListener("DOMContentLoaded", loadRoles);