import { useNavigate, useLocation } from "react-router-dom";
import { useState, useEffect } from "react";
import Swal from "sweetalert2";
import { FaChevronDown } from "react-icons/fa";
import { useGetRBACMenuQuery } from "../hooks/useRbacMenu";
import { transformRBACMenu } from "../services/rbac.service";
import logoPlaceholder from "../assets/mobLogo.svg";

const LeftMenu = () => {
  const navigate = useNavigate();
  const location = useLocation();
  const user = JSON.parse(localStorage.getItem("user") || "{}");
  const { data } = useGetRBACMenuQuery(user?.id);
  const menuGroups = transformRBACMenu(data || []);

  const [expandedGroups, setExpandedGroups] = useState<Record<string, boolean>>({});

  useEffect(() => {
  if (Array.isArray(menuGroups) && menuGroups.length > 0) {
    const newExpandedState: Record<string, boolean> = {};

    menuGroups.forEach((group: any) => {
      const hasActiveChild = group.items?.some(
        (item: any) => item.path === location.pathname
      );

      newExpandedState[group.name] = hasActiveChild
        ? true
        : (expandedGroups[group.name] || false);
    });

    setExpandedGroups(newExpandedState);
  }
}, [data, location.pathname]);

  const toggleGroup = (e: React.MouseEvent, groupName: string) => {
    e.stopPropagation();
    setExpandedGroups((prev) => ({ 
      ...prev, 
      [groupName]: !prev[groupName] 
    }));
  };

  const handleLogout = async () => {
    const result = await Swal.fire({
      title: "Logout?",
      text: "Are you sure you want to exit?",
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: "#ef4444",
    });
    if (result.isConfirmed) {
      localStorage.clear();
      navigate("/login");
    }
  };

  return (
    <div style={styles.sidebar}>
      <div style={styles.logoWrapper}>
        <img src={logoPlaceholder} alt="CMS BackOffice logo" style={styles.logoImage} />
        <h2 style={styles.logo}>CMS BackOffice</h2>
      </div>

      <div style={styles.menuContainer}>
        <ul style={styles.menu}>
          <li 
            style={{ ...styles.menuItem, ...(location.pathname === "/dashboard" ? styles.menuItemActive : {}) }}
            onClick={() => navigate("/dashboard")}
          >
            Dashboard
          </li>

          {menuGroups.map((group: any) => {
            const isChildActive = group.items?.some((item: any) => item.path === location.pathname);
            const isOpen = expandedGroups[group.name] ?? isChildActive;

            return (
              <div key={group.name}>
                <li 
                  style={styles.menuItem} 
                  onClick={(e) => toggleGroup(e, group.name)}
                >
                  {group.name}
                  <FaChevronDown 
                    style={{ 
                      transform: isOpen ? "rotate(0deg)" : "rotate(180deg)", 
                      transition: "0.3s" 
                    }} 
                  />
                </li>
                
                {isOpen && (
                  <ul style={styles.submenu}>
                    {group.items.map((item: any) => (
                      <li 
                        key={item.path} 
                        style={{ ...styles.submenuItem, ...(location.pathname === item.path ? styles.submenuItemActive : {}) }}
                        onClick={() => navigate(item.path)}
                      >
                        {item.label}
                      </li>
                    ))}
                  </ul>
                )}
              </div>
            );
          })}

          <button onClick={handleLogout} style={styles.logoutBtn}>Logout</button>
        </ul>
      </div>
    </div>
  );
};

const styles = {
  sidebar: {
    width: "250px",
    backgroundColor: "#1e293b",
    color: "white",
    padding: "20px",
    display: "flex",
    flexDirection: "column" as const,
    minHeight: "100vh",
  },
  logoWrapper: {
    display: "flex",
    alignItems: "center",
    gap: "12px",
    marginBottom: "20px",
    paddingBottom: "20px",
    borderBottom: "1px solid #334155",
  },
  logoImage: {
    width: "42px",
    height: "42px",
    borderRadius: "10px",
    background: "#fff",
    padding: "6px",
    boxShadow: "0 2px 10px rgba(0,0,0,0.1)",
  },
  logo: { 
    textAlign: "left" as const,
    margin: 0,
    fontSize: "18px",
    lineHeight: 1.1,
  },
  menuContainer: { 
    flex: 1, 
    overflowY: "visible" as const,
  },
  menu: { listStyle: "none", padding: 0, margin: 0 },
  menuItem: { 
    padding: "12px", 
    marginBottom: "8px", 
    backgroundColor: "#334155", 
    borderRadius: "6px", 
    cursor: "pointer",
    display: "flex",
    justifyContent: "space-between",
    alignItems: "center"
  },
  menuItemActive: { backgroundColor: "#06b6d4" },
  submenu: { listStyle: "none", padding: "0 0 0 15px", margin: "0 0 10px 0" },
  submenuItem: { 
    padding: "8px 12px", 
    marginTop: "5px", 
    backgroundColor: "#0f172a", 
    borderRadius: "4px", 
    cursor: "pointer", 
    fontSize: "14px" 
  },
  submenuItemActive: { backgroundColor: "#0891b2" },
  logoutBtn: {
    width: "100%",
    padding: "12px",
    backgroundColor: "#ef4444",
    color: "white",
    border: "none",
    borderRadius: "6px",
    cursor: "pointer",
    fontWeight: "bold" as const,
    marginTop: "12px",
  },
};

export default LeftMenu;