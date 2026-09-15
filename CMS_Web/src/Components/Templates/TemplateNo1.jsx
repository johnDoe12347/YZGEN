import React, { useState, useEffect, useRef } from "react";
import { IoIosArrowBack, IoIosArrowForward } from "react-icons/io";
import HeroSection from "../HomePage/HeroSection";
import Banner2 from "../HomePage/Banner2";
import Banner3 from "../Banner3";

export default function TemplateNo1({ blockData }) {
  const banners = blockData?.banners || [];

  const rawSlides = [
    <Banner2 data={banners[1]} />,
    <HeroSection data={banners[0]} />,
    <Banner3 data={banners[2]} />,
  ];

  // 1. Add cloned first slide at the end for seamless looping
  const slides = [...rawSlides, rawSlides[0]];

  const [currentSlide, setCurrentSlide] = useState(0);
  const [isTransitioning, setIsTransitioning] = useState(true);
  const isAnimatingRef = useRef(false);

  // 2. Continuous forward slide logic
  const nextSlide = () => {
    if (isAnimatingRef.current) return;
    isAnimatingRef.current = true;

    setIsTransitioning(true);
    setCurrentSlide((prev) => prev + 1);
  };

  const prevSlide = () => {
    if (isAnimatingRef.current) return;
    isAnimatingRef.current = true;

    if (currentSlide === 0) {
      // Jump to clone end without transition, then animate to last real slide
      setIsTransitioning(false);
      setCurrentSlide(slides.length - 1);
      setTimeout(() => {
        setIsTransitioning(true);
        setCurrentSlide(slides.length - 2);
      }, 20);
    } else {
      setIsTransitioning(true);
      setCurrentSlide((prev) => prev - 1);
    }
  };

  // 3. Reset position silently when reaching the cloned slide
  const handleTransitionEnd = () => {
    isAnimatingRef.current = false;
    if (currentSlide === slides.length - 1) {
      setIsTransitioning(false);
      setCurrentSlide(0); // Instantly snap back to real Slide 0 without visual jump
    }
  };

  // 4. Autoplay Interval
  useEffect(() => {
    const autoPlayInterval = setInterval(() => {
      nextSlide();
    }, 5000);

    return () => clearInterval(autoPlayInterval);
  }, [currentSlide]);

  // Active indicator index for pagination dots
  const activeDotIndex = currentSlide === slides.length - 1 ? 0 : currentSlide;

  return (
    <div className="relative w-full overflow-hidden">
      {/* Navigation Arrows */}
      <button
        onClick={prevSlide}
        className="absolute left-4 top-1/2 -translate-y-1/2 bg-red-100 text-white w-8 h-8 flex items-center justify-center rounded-full hover:bg-red-700 transition-colors z-20"
        aria-label="Previous Slide">
        <IoIosArrowBack />
      </button>

      <button
        onClick={nextSlide}
        className="absolute right-4 top-1/2 -translate-y-1/2 bg-red-100 text-white w-8 h-8 flex items-center justify-center rounded-full hover:bg-red-700 transition-colors z-20"
        aria-label="Next Slide">
        <IoIosArrowForward />
      </button>

      {/* Slide Track */}
      <div
        onTransitionEnd={handleTransitionEnd}
        className={`flex ${
          isTransitioning ? "transition-transform duration-500 ease-in-out" : ""
        }`}
        style={{ transform: `translateX(-${currentSlide * 100}%)` }}>
        {slides.map((slide, index) => (
          <div key={index} className="w-full flex-shrink-0">
            {slide}
          </div>
        ))}
      </div>

      {/* Pagination Dots */}
      <div className="absolute bottom-5 left-1/2 -translate-x-1/2 flex gap-4 z-20">
        {rawSlides.map((_, index) => (
          <span
            key={index}
            onClick={() => {
              setIsTransitioning(true);
              setCurrentSlide(index);
            }}
            className={`w-3 h-3 rounded-full transition-all cursor-pointer ${
              index === activeDotIndex ? "bg-red-100 scale-110" : "bg-gray-400"
            }`}
          />
        ))}
      </div>
    </div>
  );
}
