import React from "react";
import Card from "../../shared/Card";
import Grid from "../../shared/Grid";
import { motion } from "framer-motion";
import { fadeUp } from "../../animations";
import "./../../i18n";
import { useTranslation } from "react-i18next";

const Establishment = ({ categories }) => {
  const { t, i18n } = useTranslation();
  const changeLanguage = (lng) => {
    i18n.changeLanguage(lng);
  };
  return (
    <>
      <div className="py-5 overflow-y-hidden cusContainer mx-auto px-4 mt-10">
        <Grid className="grid grid-cols-2 lg:grid-cols-3 gap-8">
          {categories?.map((item, index) => (
            <motion.div
              variants={fadeUp(item.delay)}
              initial="hidden"
              whileInView="show"
              key={index}>
              <Card
                img={item.img}
                title={t(item.title)}
                text={t(item.text)}
                className=" text-blue 2xl:text-4xl font-bold lg:text-3xl md:text-2xl bg-seconary space-y-2 hover:scale-105 transition-all duration-200 cursor-pointer"
              />
            </motion.div>
          ))}
        </Grid>
      </div>
    </>
  );
};

export default Establishment;
