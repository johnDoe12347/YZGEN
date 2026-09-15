// type Astyle = { width: string; padding: string; backgroundColor: string; color: string; display: string; justifyContent: string; alignItems: string; fontSize: string; position: string; bottom: number; }

const Footer = () => {
  return (
    <footer  className="w-full py-4 px-20 bg-black flex justify-between item-center text-[14px] fixed bottom-0">
      <div className="text-white">
        © 2026 CMS Admin Panel
      </div>

      <div>

      </div>
    </footer>
  );
};

// const style:Astyle= {
//     width: "100%",
//     padding: "15px 20px",
//     backgroundColor: "#1e293b",
//     color: "white",
//     display: "flex",
//     justifyContent: "space-between",
//     alignItems: "center",
//     fontSize: "14px",
//     position: "fixed",
//     bottom: 0,
// };

export default Footer;