// src/i18n.js
import i18n from "i18next";
import { initReactI18next } from "react-i18next";
const resources = {
  en: {
    translation: {
      templateNo7: {
        title: "Still have questions?",
        subtitle: "We are here to help.",
        contactUs: "Contact Us",
      },
    },
  },
  my: {
    translation: {
      templateNo7: {
        title: "မေးမြန်းလိုသည်များ ရှိပါသလား။",
        subtitle: "ကူညီဆောင်ရွက်ပေးရန် အသင့်ရှိပါသည်။",
        contactUs: "ဆက်သွယ်ရန်",
      },
    },
  },
  ch: {
    translation: {
      templateNo7: {
        title: "您有什么问题吗？",
        subtitle: "我们随时准备提供协助。",
        contactUs: "联系我们",
      },
    },
  },
};
const savedLang = localStorage.getItem("app_lang") || "en";

i18n.use(initReactI18next).init({
  resources,
  lng: savedLang,
  fallbackLng: "en",
  interpolation: {
    escapeValue: false,
  },
});

export default i18n;
