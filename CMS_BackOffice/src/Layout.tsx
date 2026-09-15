import { useState } from "react";
import { Outlet } from "react-router-dom";

import LeftMenu from "./components/LeftMenu";
import Footer from "./components/Footer";
import "./App.css"

const Layout = () => {
  const [isOpen, setIsOpen] = useState(true);

  return (
    <div style={styles.wrapper}>
      {/* LEFT MENU */}
      {isOpen && <LeftMenu />}

      {/* MAIN AREA */}
      <div
        style={{
          ...styles.main,
          marginLeft: isOpen ? 250 : 0,
        }}
      >
        {/* HAMBURGER BUTTON */}
        <button
          onClick={() => setIsOpen(!isOpen)}
          style={styles.hamburger}
        >
          ☰
        </button>

        <Outlet />

        <Footer />
      </div>
    </div>
  );
};

const styles: any = {
  wrapper: {
    display: "flex",
  },

  main: {
    flex: 1,
    minHeight: "100vh",
    transition: "0.3s",
    backgroundColor: "#f1f5f9",
  },

  hamburger: {
    margin: "10px",
    padding: "10px 15px",
    fontSize: "20px",
    cursor: "pointer",
  },
};

export default Layout;