import React, { useState, useEffect } from "react";
import { IoIosArrowBack, IoIosArrowForward } from "react-icons/io";
import HeroSection from "./HeroSection";
import Banner2 from "./Banner2";

export default function HomeSlider({ data }) {
  // 1. Array of your individual component elements
  const slides = [<HeroSection data={data} />, <Banner2 />, <Banner2 />];

  const [currentSlide, setCurrentSlide] = useState(0);

  const nextSlide = () => {
    setCurrentSlide((prev) => (prev === slides.length - 1 ? 0 : prev + 1));
  };

  const prevSlide = () => {
    setCurrentSlide((prev) => (prev === 0 ? slides.length - 1 : prev - 1));
  };

  // 2. Global interval handles autoplay safely
  useEffect(() => {
    const autoPlayInterval = setInterval(() => {
      nextSlide();
    }, 4000); // Adjusted to 4s so users have time to read different components

    return () => clearInterval(autoPlayInterval);
  }, [currentSlide]);

  return (
    <div className="relative w-full overflow-hidden">
      {/* Slider Nav Arrows */}
      <button
        onClick={prevSlide}
        className="absolute left-4 top-1/2 -translate-y-1/2 bg-dark-red text-white w-8 h-8 flex items-center justify-center rounded-sm hover:bg-red-700 transition-colors z-20"
        aria-label="Previous Slide">
        <IoIosArrowBack />
      </button>
      <button
        onClick={nextSlide}
        className="absolute right-4 top-1/2 -translate-y-1/2 bg-dark-red text-white w-8 h-8 flex items-center justify-center rounded-sm hover:bg-red-700 transition-colors z-20"
        aria-label="Next Slide">
        <IoIosArrowForward />
      </button>

      {/* Slide Wrapper with Smooth Transition */}
      <div
        className="flex transition-transform duration-500 ease-in-out"
        style={{ transform: `translateX(-${currentSlide * 100}%)` }}>
        {slides.map((slide, index) => (
          <div key={index} className="w-full flex-shrink-0">
            {slide}
          </div>
        ))}
      </div>

      {/* Pagination Dots */}
      <div className="absolute bottom-20 left-1/2 -translate-x-1/2 flex gap-4 z-20">
        {slides.map((_, index) => (
          <span
            key={index}
            onClick={() => setCurrentSlide(index)}
            className={`w-3 h-3 rounded-full transition-all cursor-pointer ${
              index === currentSlide ? "bg-dark-red scale-110" : "bg-gray-400"
            }`}
          />
        ))}
      </div>
    </div>
  );
}
