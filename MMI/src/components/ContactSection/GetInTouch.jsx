import React, { useRef, useState } from "react";
import emailjs from "@emailjs/browser";
import FocusIcon from "../../shared/FocusIcon";
import HeaderT from "../../shared/HeaderT";
import Container from "../../shared/Container";
import Input from "../../shared/Input";
import Button from "../../shared/Button";
import Swal from "sweetalert2";
import "./../../i18n";
import { useTranslation } from "react-i18next";

const GetInTouch = ({ title, hours, mail, question, rawData = [] }) => {
  const { t, i18n } = useTranslation();
  const formRef = useRef(null);
  const [isSending, setIsSending] = useState(false);

  const currentLang = i18n.language;

  // Extract Titles from the specific section row block passed down
  const firstTitle =
    currentLang === "mm"
      ? title?.["Title-MM"] || title?.Title
      : title?.Title || "Get In Touch";
  const secondTitle =
    currentLang === "mm"
      ? title?.["Text-MM"] || title?.Text
      : title?.Text || "";

  const onSubmit = async (event) => {
    event.preventDefault();
    setIsSending(true);

    // Replace these strings with your actual EmailJS dashboard credentials
    const SERVICE_ID = import.meta.env.VITE_SERVICE_ID;
    const TEMPLATE_ID = import.meta.env.VITE_TEMPLATE_ID_C;
    const PUBLIC_KEY = import.meta.env.VITE_PUBLIC_KEY;

    try {
      const result = await emailjs.sendForm(
        SERVICE_ID,
        TEMPLATE_ID,
        formRef.current,
        PUBLIC_KEY,
      );

      if (result.text === "OK") {
        Swal.fire({
          title: "Success!",
          text: "Your message has been submitted successfully via EmailJS!",
          icon: "success",
          confirmButtonColor: "#592EA9",
        });
        event.target.reset();
      } else {
        throw new Error("Failed to deliver your message.");
      }
    } catch (error) {
      Swal.fire({
        title: "Error",
        text: error.text || error.message || "Failed to submit form",
        icon: "error",
        confirmButtonColor: "#592EA9",
      });
      console.error("EmailJS error:", error);
    } finally {
      setIsSending(false);
    }
  };

  return (
    <div className="h-auto" id="get-in-touch">
      <Container className="cusContainer mx-auto">
        {/* Dynamic header texts bound directly from spreadsheet section titles */}
        <div className="flex flex-col justify-center items-center">
          <FocusIcon text={firstTitle} className="py-2" />
          <HeaderT className="xl:text-5xl pt-2">{secondTitle}</HeaderT>
        </div>

        {/* Form element targets formRef tracking pointer */}
        <form ref={formRef} onSubmit={onSubmit}>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6 pt-10">
            {/* Note: Ensure the "name" attributes match your EmailJS Template Variables exactly */}
            <Input
              placeholder={t("ContactUsText9")}
              name="user_name"
              type="text"
              required
            />
            <Input
              placeholder={t("ContactUsText10")}
              name="user_email"
              type="email"
              required
            />
            <Input
              placeholder={t("ContactUsText11")}
              name="user_phone"
              type="tel"
              required
            />
            <select
              name="inquiry_type"
              defaultValue="General Inquiry"
              className="bg-white border border-gray-300 text-gray-600 placeholder:text-gray-500 p-4 focus:outline-none focus:border-[#592EA9] rounded-sm transition-colors">
              <option value="General Inquiry">General Inquiry</option>
              <option value="Sale Support">Sale Support</option>
              <option value="PartnerShip">PartnerShip</option>
              <option value="Technical Support">Technical Support</option>
            </select>
          </div>

          <div className="grid grid-cols-1 gap-6 mt-6">
            <Input
              placeholder={t("ContactUsText14")}
              className="py-10 text-start placeholder:align-top leading-none"
              name="message"
              required
              as="textarea"
            />
          </div>

          <div className="flex justify-center items-center pt-8 pb-16">
            <Button
              type="submit"
              disabled={isSending}
              className={`text-white bg-gradient-to-b from-purple to-purple-100 xl:px-12 xl:py-3 context-center ${
                isSending ? "opacity-70 cursor-not-allowed" : "cursor-pointer"
              }`}>
              {isSending ? "Sending..." : t("ContactUsText15")}
            </Button>
          </div>
        </form>
      </Container>
    </div>
  );
};

export default GetInTouch;
