import React from "react";
import { delay, motion } from "framer-motion";
import { fadeUp, scaleUp } from "../../animation";
import { useTemplateApi5 } from "../../Hooks/useTemplateApi5";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

export default function TemplateNo5({ blockData }) {
  const apiPageData = blockData;
  if (!apiPageData) return null;
  const getYouTubeEmbedUrl = (url) => {
    if (!url) return null;
    if (url.includes("/embed/")) return url;
    const regExp =
      /^.*(youtu.be\/|v\/|u\/\w\/|embed\/|watch\?v=|\&v=)([^#\&\?]*).*/;
    const match = url.match(regExp);
    if (match && match[2].length === 11) {
      return `https://www.youtube-nocookie.com/embed/${match[2]}?autoplay=1&mute=1`;
    }
    return url;
  };

  const youtubeEmbedUrl = getYouTubeEmbedUrl(apiPageData.youtube_video_url);
  const directVideoUrl = apiPageData.video_url;
  return (
    <section className="w-full bg-nude px-4 lg:px-0 xl:py-20 md:py-15">
      <div className="cusContainer w-full mx-auto grid grid-cols-1 lg:grid-cols-2 gap-12 lg:gap-40 items-center">
        {/* RIGHT COLUMN: (YouTube / Native Video / Fallback Image) */}
        <motion.div
          variants={scaleUp(0.5)}
          initial="hidden"
          whileInView="show"
          className="relative w-full aspect-[4/3] sm:aspect-[16/10] lg:aspect-[4/3] rounded-[24px] overflow-hidden shadow-sm group bg-black">
          {youtubeEmbedUrl ? (
            /* 1. Render YouTube Iframe if it exists */
            <iframe
              src={youtubeEmbedUrl}
              title={apiPageData.title}
              className="w-full h-full border-0 object-cover"
              allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
              allowFullScreen
            />
          ) : directVideoUrl ? (
            <video
              src={directVideoUrl}
              autoPlay
              loop
              muted
              playsInline
              className="w-full h-full object-cover transition-transform duration-500 group-hover:scale-105"
            />
          ) : (
            <img
              src={apiPageData.featured_desktop_image_left}
              alt={apiPageData.title}
              className="w-full h-full object-cover transition-transform duration-500 group-hover:scale-105"
            />
          )}
          {/* Semi-transparent dark overlay on hover (only visible over structural image fallbacks) */}
          {!youtubeEmbedUrl && (
            <div className="absolute inset-0 bg-black/5 transition-colors group-hover:bg-black/10 pointer-events-none"></div>
          )}
        </motion.div>

        {/* LEFT COLUMN: Text Content */}
        <div className="flex flex-col text-left">
          {/* Decorative Red Bar */}
          <div className="w-12 h-[3px] bg-red-100 mb-6"></div>

          {/* Main Heading */}
          {/* <motion.h2
            variants={fadeUp(0.5)}
            initial="hidden"
            whileInView="show"
            className="text-2xl md:text-3xl lg:text-[34px] font-bold text-zinc-800 leading-tight mb-6 tracking-tight"
            dangerouslySetInnerHTML={{
              __html: apiPageData.title || "Dynamic Title",
            }}></motion.h2> */}
          <HeaderText text={apiPageData.title} />
          <BodyText text={apiPageData.short_description} />
          {/* Description Paragraph */}
          {/* <motion.p
            variants={fadeUp(0.6)}
            initial="hidden"
            whileInView="show"
            className="text-sm md:text-base lg:text-lg text-zinc-600 font-normal leading-relaxed mb-8 max-w-xl dynamic-content text-justify"
            dangerouslySetInnerHTML={{
              __html:
                apiPageData.short_description ||
                "Dynamic description text goes here.",
            }}></motion.p> */}

          {/* Call to Action Link */}
          {/* temporary close */}
          {/* <div>
            <a
              href="#"
              className="text-red-100 text-sm font-semibold tracking-wide inline-flex items-center gap-2 hover:underline transition-all">
              {apiPageData.route_url || "See more Informations"}
            </a>
          </div> */}
        </div>
      </div>
    </section>
  );
}
