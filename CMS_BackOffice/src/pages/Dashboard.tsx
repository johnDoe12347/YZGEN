import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { Chart as ChartJS, CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend } from "chart.js";
import { Bar } from "react-chartjs-2";

import LeftMenu from "../components/LeftMenu";
import Footer from "../components/Footer";
import { useGetAllDepartmentsQuery } from "../hooks/useDepartments";
import { useGetAllUsersQuery } from "../hooks/useUser";
import { useGetAllUserRolesQuery } from "../hooks/useUserRole";
import { useGetAllRolesQuery } from "../hooks/useRole";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";

ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend);

const Dashboard = () => {
  const navigate = useNavigate();

  useEffect(() => {
    const token = localStorage.getItem("token");

    if (!token) {
      navigate("/login");
    }
  }, [navigate]);

  const user = JSON.parse(localStorage.getItem("user") || "{}");

  const { data: allUserRoles = [] } = useGetAllUserRolesQuery();
  const { data: allRoles = [] } = useGetAllRolesQuery();
  const { data: rbacData = [] } = useGetRBACMenuQuery(user?.id);

  const isSystemUser = Number(user?.is_system_user || 0) === 1;
  const assignedRoleIds: number[] = Array.isArray(allUserRoles)
    ? allUserRoles
        .filter((ur: any) => ur.user_id === user?.id)
        .map((ur: any) => Number(ur.role_id))
    : [];
  const isRoleSystemUser = Array.isArray(allRoles)
    ? allRoles.some(
        (role: any) =>
          assignedRoleIds.includes(Number(role.id)) &&
          Number(role.is_system_role || 0) === 1
      )
    : false;

  const { data: departments = [], isLoading: isDeptLoading } = useGetAllDepartmentsQuery();
  const { data: users = [], isLoading: isUserLoading } = useGetAllUsersQuery();

  const isLoading = isDeptLoading || isUserLoading;

  const chartData = {
    labels: ["Users", "Departments", "Roles"],
    datasets: [
      {
        data: [users.length, departments.length, allRoles.length],
        backgroundColor: ["#3b82f6", "#10b981", "#f59e0b"],
        borderRadius: 6,
      },
    ],
  };

  const chartOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        display: false, // Hides the legend showing 'undefined'
      },
      title: {
        display: true,
        text: "Overview Statistics",
      },
    },
  };

  return (
    <div style={styles.appContainer}>
      {/* LEFT MENU */}
      <LeftMenu />

      <div style={styles.wrapper}>
        {/* MAIN CONTENT */}
        <div style={styles.main}>
          <h1>Dashboard</h1>

          {/* CARDS */}
          <div style={styles.cardContainer}>
            <div
              style={{ ...styles.card, ...((isSystemUser || isRoleSystemUser || (rbacData && rbacData.find((i: any) => i.menu_path === '/user' && i.enable_read === 1))) ? styles.cardLink : styles.cardDisabled) }}
              onClick={() => (isSystemUser || isRoleSystemUser || (rbacData && rbacData.find((i: any) => i.menu_path === '/user' && i.enable_read === 1))) && navigate("/user")}
            >
              <h3>Total Users</h3>
              <p>{isLoading ? "Loading..." : users.length}</p>
            </div>

            <div
              style={{ ...styles.card, ...((isSystemUser || isRoleSystemUser || (rbacData && rbacData.find((i: any) => i.menu_path === '/department' && i.enable_read === 1))) ? styles.cardLink : styles.cardDisabled) }}
              onClick={() => (isSystemUser || isRoleSystemUser || (rbacData && rbacData.find((i: any) => i.menu_path === '/department' && i.enable_read === 1))) && navigate("/department")}
            >
              <h3>Departments</h3>
              <p>{isLoading ? "Loading..." : departments.length}</p>
            </div>

            <div
              style={{ ...styles.card, ...((isSystemUser || isRoleSystemUser || (rbacData && rbacData.find((i: any) => i.menu_path === '/role' && i.enable_read === 1))) ? styles.cardLink : styles.cardDisabled) }}
              onClick={() => (isSystemUser || isRoleSystemUser || (rbacData && rbacData.find((i: any) => i.menu_path === '/role' && i.enable_read === 1))) && navigate("/role")}
            >
              <h3>Roles</h3>
              <p>{allRoles.length}</p>
            </div>

            <div
              style={{ ...styles.card, ...((isSystemUser || isRoleSystemUser || (rbacData && rbacData.find((i: any) => i.menu_path === '/profile' && i.enable_read === 1))) ? styles.cardLink : styles.cardDisabled) }}
              onClick={() => (isSystemUser || isRoleSystemUser || (rbacData && rbacData.find((i: any) => i.menu_path === '/profile' && i.enable_read === 1))) && navigate("/profile")}
            >
              <h3>Logged User</h3>
              <p>{user?.name || "Admin"}</p>
            </div>
          </div>

          {/* CHART SECTION */}
          <div style={styles.chartBox}>
            <div style={{ height: "300px" }}>
              <Bar data={chartData} options={chartOptions} />
            </div>
          </div>
        </div>

        {/* FOOTER */}
        <Footer />
      </div>
    </div>
  );
};

const styles: Record<string, any> = {
  appContainer: {
    display: "flex",
    minHeight: "100vh",
    width: "100%",
    backgroundColor: "#f1f5f9",
  },

  wrapper: {
    display: "flex",
    flexDirection: "column",
    flex: 1,
    minHeight: "100vh",
    backgroundColor: "#f1f5f9",
  },

  main: {
    flex: 1,
    padding: "20px",
  },

  cardContainer: {
    display: "grid",
    gridTemplateColumns: "repeat(auto-fit, minmax(200px, 1fr))",
    gap: "20px",
    marginTop: "20px",
  },

  card: {
    background: "#fff",
    padding: "20px",
    borderRadius: "12px",
    boxShadow: "0 2px 10px rgba(0,0,0,0.1)",
  },

  cardLink: {
    cursor: "pointer",
    boxShadow: "0 6px 18px rgba(0,0,0,0.12)",
  },

  cardDisabled: {
    cursor: "default",
    opacity: 0.7,
  },

  chartBox: {
    marginTop: "30px",
    backgroundColor: "white",
    padding: "20px",
    borderRadius: "12px",
    boxShadow: "0 2px 10px rgba(0,0,0,0.1)",
  },
};

export default Dashboard;