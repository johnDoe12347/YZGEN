<!DOCTYPE html>
<html lang="en">

<head>
  <meta charset="UTF-8">
  <title>Home - School Management System</title>
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <!-- Font Awesome -->
  <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css">
  <!-- In your layouts/app.blade.php <head> section -->
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap" rel="stylesheet">

  <!-- Ionicons -->
  <script type="module" src="https://unpkg.com/ionicons@7.1.0/dist/ionicons/ionicons.esm.js"></script>
  <script nomodule src="https://unpkg.com/ionicons@7.1.0/dist/ionicons/ionicons.js"></script>
  <!-- Tailwind CSS -->
  <script src="https://cdn.jsdelivr.net/npm/@tailwindcss/browser@4"></script>
  <style type="text/tailwindcss">
    @theme {
        --color-green: #1A595D;
        --color-green-100:#96BB7C;
        --color-green-200:#1EB28F;
        --color-darkblue: #252B42;
        --color-red: #E74040;
      }
    </style>
</head>

<body class=" h-screen flex flex-col " style="font-family: 'Inter', sans-serif;">
  <!-- Navigation -->
  <div class="bg-[url(/public/homeImg/topBar.png)] shadow-md ">
    <div class="flex justify-center items-center text-3xl text-white font-bold p-4 italic">
      <p>Back to School!</p>
    </div>
  </div>
  <div class="w-full h-screen  mx-auto ">
    <nav class="bg-blue-200 py-2">
      <div class="max-w-[1200px] mx-auto flex justify-between items-center px-4">
        <!-- Logo -->
        <div class="flex items-center">
          <img src="/public/logotype-container.svg" alt="School Logo" class="h-10">
        </div>

        <!-- Hamburger button (mobile only) -->
        <div class="md:hidden">
          <button id="menu-btn" class="text-gray-700 focus:outline-none">
            <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16" />
            </svg>
          </button>
        </div>

        <!-- Desktop Navigation links -->
        <ul class="hidden md:flex gap-6 text-gray-700 font-semibold">
          <li><a href="">Home</a></li>
          <li><a href="">Product</a></li>
          <li><a href="">Contact</a></li>
        </ul>

        <!-- Desktop Buttons -->
        <div class="hidden md:flex gap-4">
          <a href="{{ route('login') }}"
            class="bg-[#1A595D] text-white px-4 py-2 rounded-md hover:bg-green-200/70 cursor-pointer">
            Login
          </a>
          <button class="bg-[#1A595D] text-white px-4 py-2 rounded-md flex items-center gap-1 hover:bg-green-200/70">
            Register Now →
          </button>
        </div>
      </div>

      <!-- Mobile Sliding Menu -->
      <div id="mobile-menu"
        class="fixed top-0 right-0 h-full w-64 bg-blue-100 shadow-lg transform translate-x-full transition-transform duration-300 md:hidden z-50">
        <div class="flex justify-end p-4">
          <button id="close-btn" class="text-gray-700 focus:outline-none text-2xl">&times;</button>
        </div>
        <ul class="flex flex-col gap-4 p-4 text-gray-700 font-semibold">
          <li><a href="">Home</a></li>
          <li><a href="">Product</a></li>
          <li><a href="">Contact</a></li>
          <li>
            <a href="{{ route('login') }}"
              class="block text-center bg-[#1A595D] text-white px-4 py-2 rounded-md hover:bg-green-200/70">
              Login
            </a>
          </li>
          <li>
            <button class="w-full bg-[#1A595D] text-white px-4 py-2 rounded-md hover:bg-green-200/70">
              Register Now →
            </button>
          </li>
        </ul>
      </div>

      <!-- Overlay when menu open -->
      <div id="overlay" class="fixed inset-0 bg-black/30 hidden z-40 md:hidden"></div>
    </nav>

    {{-- Hero Section --}}
    <div
      class="w-full h-screen mx-auto flex items-center gap-8 md:justify-normal bg-[url(/public/homeImg/heroBg.png)] bg-cover bg-center">
      <div class=" max-w-[1200px]  md:gap-3 translate-x-5 -translate-y-20 md:translate-y-0  md:translate-x-70">
        <div class="md:w-[400px] w-fit md:py-6 text-xs md:text-2xl text-darkblue">
          <p class=" font-bold">အဖိုးတန်သော သင့်ကလေးငယ် အနာဂါတ်အတွက်</p>
          <p class=" text-lg md:text-[58px] font-bold leading-16 md:py-6">TOP ONE Private School</p>
          <p class="text-green-100 text-xs md:text-lg pb-2">
            ကျောင်းအပ်နှံရန် နှိပ်ပါ
          </p>
        </div>
        <div class="flex gap-4">
          <button
            class="bg-green-100 rounded-sm  text-xs md:text-lg text-white font-bold px-4 hover:bg-transparent hover:border hover:border-green-100 hover:text-green-100 cursor-pointer">Register
            Now</button>
          <button
            class="bg-transparent border border-green-100 text-xs md:text-lg font-bold hover:text-white hover:bg-green-100 text-green-100 rounded-sm p-2 md:py-3 md:px-4">
            Learn More
          </button>
        </div>
      </div>
    </div>
  </div>

  {{-- guide video --}}
  <div class="md:-mt-14 -mt-20 mx-auto">
    <img src="/public/homeImg/vector2.svg" alt="" />
  </div>

  {{-- process --}}
  <div>
    <div class="flex flex-col justify-center items-center mt-4 max-w-[1200px] mx-auto">
      <p>The process of success the class!</p>
      <svg xmlns="http://www.w3.org/2000/svg" width="92" height="13" viewBox="0 0 92 13" fill="none">
        <g clipPath="url(#clip0_1498_68672)">
          <path
            d="M0.136101 11.1148C1.25 10.8704 1.35475 9.37936 2.52103 9.2327C2.64674 8.70193 3.15656 8.61813 3.5267 8.3737C3.77811 8.15022 4.02952 7.92674 4.38569 8.19212V8.2026C4.43108 7.6439 4.93042 7.85341 5.22025 7.71025C5.38436 7.74167 5.35294 7.33662 5.59387 7.54613C6.27129 6.88617 7.1268 7.00489 7.95437 7.01537C8.01024 6.86172 7.75185 6.51254 8.05563 6.56143C9.13113 6.73253 9.95171 5.81766 10.9993 5.93987C11.1494 5.95733 11.331 5.97479 11.4008 5.75131C11.558 5.25198 11.6173 5.18563 12.0224 5.41959C12.5427 5.71989 12.9093 5.65005 13.2236 5.1577C13.1328 5.10881 12.9687 5.06691 12.9652 5.01453C12.9547 4.82946 13.1084 4.81899 13.2515 4.83295C14.4527 4.37203 15.7272 4.21839 16.9773 3.94602C16.8586 3.85873 16.7399 3.76794 16.5932 3.65969C16.9145 3.56192 17.124 3.70159 17.3405 3.80635C18.0773 3.66667 18.8909 3.71207 19.5473 3.45367C20.5949 3.04163 21.6739 2.81815 22.7459 2.61912C26.0492 2.00106 29.3874 1.63092 32.7431 1.36903C36.4968 1.07222 40.2506 0.866203 44.0113 0.764939C47.2937 0.67415 50.5725 0.810333 53.8549 1.01984C55.9465 1.15254 58.0416 1.26427 60.1332 1.43887C62.0712 1.59949 64.0092 1.76361 65.9262 2.10232C67.6582 2.40611 69.4216 2.52484 71.1291 2.96132C71.4329 2.9264 71.7402 2.86005 71.9986 3.10099C72.2884 2.97878 72.5642 2.99624 72.8855 3.02417C73.7096 3.09401 74.2578 3.9146 75.1203 3.79587C76.6707 3.58287 78.0604 4.26029 79.5095 4.58154C82.8966 5.33578 86.0393 6.79189 89.2379 8.08388C89.4858 8.18514 89.5836 8.4156 89.6464 8.57972C89.9432 9.34444 90.0864 9.52601 90.907 9.93107C91.2946 10.1231 91.7695 10.2069 92.0034 10.6574C91.539 10.9542 91.2492 10.584 90.8965 10.4688C90.6975 10.406 90.4076 10.1196 90.2296 10.591C90.0445 11.0834 90.5089 10.9228 90.6521 11.0694C90.7987 11.2231 91.2352 10.9612 91.2073 11.3976C91.1898 11.7049 90.8302 11.684 90.6591 11.8586C90.5019 12.0192 90.1946 11.8621 90.0585 12.103C90.2086 12.1659 90.3553 12.2497 90.5159 12.2811C90.7149 12.3195 90.9524 12.3265 90.8651 12.6023C90.7533 12.9515 90.5857 12.6582 90.4426 12.6023C90.233 12.5185 90.02 12.4382 89.8105 12.3579C89.7721 12.3474 89.7302 12.33 89.6883 12.309C88.749 11.8935 87.8027 11.4919 86.8739 11.0554C86.626 10.9402 86.5387 10.9856 86.4269 11.2056C86.2838 11.4884 86.5282 11.443 86.6469 11.5059C87.0415 11.7154 87.4326 11.9249 87.8272 12.1309C87.8621 12.1763 87.883 12.2182 87.89 12.2601C88.0995 12.5465 88.6233 12.3335 88.7944 12.749C88.3998 12.8468 88.0786 12.7944 87.8237 12.4801C86.4583 11.911 85.0092 11.6456 83.5915 11.2615C83.2109 11.3837 84.049 11.9214 83.3611 11.9389C83.0224 11.9354 82.6278 12.0471 82.3519 11.911C80.6165 11.045 78.7274 10.7202 76.8802 10.2558C72.9902 9.27809 69.0305 8.67749 65.0742 8.06292C62.368 7.6439 59.6618 7.19345 56.9452 6.88268C53.4358 6.48111 49.9125 6.13542 46.3823 6.03415C39.6919 5.84559 33.0085 6.02368 26.339 6.57539C22.3653 6.90363 18.4055 7.38201 14.5121 8.23403C10.5628 9.10001 6.47382 9.40729 2.74103 11.1462C2.56294 11.251 2.38485 11.3557 2.20327 11.4605C2.0636 11.5862 1.92393 11.7573 1.71791 11.6141C1.69347 11.5967 1.79822 11.3872 1.84361 11.265C1.3757 11.2335 1.08937 11.6141 0.701775 11.7643C0.499252 11.8411 0.223389 11.9179 0.132599 11.6246C0.087204 11.478 -0.139771 11.1846 0.13958 11.1218L0.136101 11.1148Z"
            fill="#1EB28F" />
          <path d="M50.6284 0.32464H49.3469C49.6996 0.177982 50.0453 0.160523 50.6284 0.32464Z" fill="#23D0A6" />
          <path
            d="M38.1313 0.527467C38.0196 0.541434 37.9113 0.520483 37.8555 0.40176C37.8415 0.237643 37.9672 0.234151 38.0755 0.220183C38.1872 0.206216 38.3164 0.220183 38.3443 0.34589C38.3827 0.506516 38.2361 0.5135 38.1313 0.527467Z"
            fill="#23D0A6" />
          <path
            d="M58.7402 1.01292C58.4993 0.950068 58.2584 0.883722 57.8708 0.782459C58.2933 0.712621 58.5621 0.625325 58.7402 1.01292Z"
            fill="#23D0A6" />
          <path
            d="M46.77 0.359765C46.4452 0.359765 46.1205 0.359765 45.7923 0.359765C44.8076 0.359765 43.8229 0.359765 42.8382 0.356273H40.984C40.4043 0.352781 39.8247 0.352781 39.2485 0.352781V0.230566C39.8282 0.230566 40.4078 0.230566 40.984 0.230566C41.5531 0.220091 42.1258 0.209615 42.695 0.19914C44.0044 -0.0662417 45.3104 -0.0627499 46.6198 0.195648C46.6687 0.206123 46.7176 0.213107 46.7665 0.220091C47.1157 0.234058 47.4753 0.132794 47.856 0.289928C47.4753 0.447062 47.1157 0.349289 46.7665 0.359765H46.77Z"
            fill="#23D0A6" />
          <path
            d="M35.5156 0.446907C35.7042 0.345643 35.8822 0.366594 36.0708 0.481825C35.8962 0.481825 35.7042 0.638959 35.5156 0.446907Z"
            fill="#23D0A6" />
          <path
            d="M29.485 1.15882C29.4431 1.17278 29.3768 1.09596 29.3209 1.06105C29.3628 1.00518 29.4047 0.949306 29.4606 0.875977C29.5339 0.931846 29.5863 0.970257 29.6387 1.00867C29.5863 1.06105 29.5444 1.14136 29.485 1.15882Z"
            fill="#23D0A6" />
        </g>
        <defs>
          <clipPath id="clip0_1498_68672">
            <rect width="92" height="12.7802" fill="white" transform="matrix(-1 0 0 1 92 0)" />
          </clipPath>
        </defs>
      </svg>
      <div>
        <img src="/public/homeImg/processImg.svg" alt="" />
      </div>
    </div>
  </div>

  {{-- Action --}}
  <div class="  bg-[#F3F3F3] mt-10 md:mt-20">
    <div class="flex justify-center flex-wrap gap-4 items-center my-10 text-center  md:my-30 max-w-[1200px] mx-auto">
      <div class="md:w-[400px] text-darkblue text-center md:text-left">
        <div class="w-[80px] h-1 bg-red my-2 translate-x-40 md:translate-x-0"></div>
        <p class="md:text-[40px] text-xl font-bold py-4 text-center md:text-left">
          ရလဒ်များကို ဘယ်လို စစ်ဆေးမလဲ
        </p>
        <p class="text-gray-500 text-[14px] text-center md:text-left">
          ကျောင်းမှ ပေးအပ်ထားသော User Account ဖြင့် ကြိုက် နှစ်သက်သော
          အချိန်တွင် school management system ဝင်ရောက်၍ ကျောင်းသားများ၏
          တိုးတက်မှု နှင့် အရည်အသွေးများအား စစ်ဆေးနိုင်ပါသည်။
        </p>

        <button
          class="text-green-100 bg-transparent flex justify-center items-center gap-2 text-[14px] mt-4 translate-x-40 md:translate-x-0">
          ပိုမိုလေ့လာရန် <i class="fa-solid fa-chevron-right"></i>
        </button>
      </div>
      <div>
        <img src="/public/homeImg/actionImg.png" alt="" />
      </div>
    </div>
    <div>
      <img src="/public/homeImg/LearningStep.svg" alt="" />
    </div>
  </div>

  {{-- about and knowledge --}}
  <div class="w-full md:max-w-[1200px] mx-auto ">
    <div>
      <div class="flex flex-col items-center justify-center mt-6">
        <p class="font-bold xl:text-[44px] text-lg md:text-xl">
          ဘာကြောင့် TOP ONE မှာ ကျောင်းအပ်နှံသင့်သလဲ
        </p>
        <svg xmlns="http://www.w3.org/2000/svg" width="92" height="13" viewBox="0 0 92 13" fill="none">
          <g clipPath="url(#clip0_1498_68672)">
            <path
              d="M0.136101 11.1148C1.25 10.8704 1.35475 9.37936 2.52103 9.2327C2.64674 8.70193 3.15656 8.61813 3.5267 8.3737C3.77811 8.15022 4.02952 7.92674 4.38569 8.19212V8.2026C4.43108 7.6439 4.93042 7.85341 5.22025 7.71025C5.38436 7.74167 5.35294 7.33662 5.59387 7.54613C6.27129 6.88617 7.1268 7.00489 7.95437 7.01537C8.01024 6.86172 7.75185 6.51254 8.05563 6.56143C9.13113 6.73253 9.95171 5.81766 10.9993 5.93987C11.1494 5.95733 11.331 5.97479 11.4008 5.75131C11.558 5.25198 11.6173 5.18563 12.0224 5.41959C12.5427 5.71989 12.9093 5.65005 13.2236 5.1577C13.1328 5.10881 12.9687 5.06691 12.9652 5.01453C12.9547 4.82946 13.1084 4.81899 13.2515 4.83295C14.4527 4.37203 15.7272 4.21839 16.9773 3.94602C16.8586 3.85873 16.7399 3.76794 16.5932 3.65969C16.9145 3.56192 17.124 3.70159 17.3405 3.80635C18.0773 3.66667 18.8909 3.71207 19.5473 3.45367C20.5949 3.04163 21.6739 2.81815 22.7459 2.61912C26.0492 2.00106 29.3874 1.63092 32.7431 1.36903C36.4968 1.07222 40.2506 0.866203 44.0113 0.764939C47.2937 0.67415 50.5725 0.810333 53.8549 1.01984C55.9465 1.15254 58.0416 1.26427 60.1332 1.43887C62.0712 1.59949 64.0092 1.76361 65.9262 2.10232C67.6582 2.40611 69.4216 2.52484 71.1291 2.96132C71.4329 2.9264 71.7402 2.86005 71.9986 3.10099C72.2884 2.97878 72.5642 2.99624 72.8855 3.02417C73.7096 3.09401 74.2578 3.9146 75.1203 3.79587C76.6707 3.58287 78.0604 4.26029 79.5095 4.58154C82.8966 5.33578 86.0393 6.79189 89.2379 8.08388C89.4858 8.18514 89.5836 8.4156 89.6464 8.57972C89.9432 9.34444 90.0864 9.52601 90.907 9.93107C91.2946 10.1231 91.7695 10.2069 92.0034 10.6574C91.539 10.9542 91.2492 10.584 90.8965 10.4688C90.6975 10.406 90.4076 10.1196 90.2296 10.591C90.0445 11.0834 90.5089 10.9228 90.6521 11.0694C90.7987 11.2231 91.2352 10.9612 91.2073 11.3976C91.1898 11.7049 90.8302 11.684 90.6591 11.8586C90.5019 12.0192 90.1946 11.8621 90.0585 12.103C90.2086 12.1659 90.3553 12.2497 90.5159 12.2811C90.7149 12.3195 90.9524 12.3265 90.8651 12.6023C90.7533 12.9515 90.5857 12.6582 90.4426 12.6023C90.233 12.5185 90.02 12.4382 89.8105 12.3579C89.7721 12.3474 89.7302 12.33 89.6883 12.309C88.749 11.8935 87.8027 11.4919 86.8739 11.0554C86.626 10.9402 86.5387 10.9856 86.4269 11.2056C86.2838 11.4884 86.5282 11.443 86.6469 11.5059C87.0415 11.7154 87.4326 11.9249 87.8272 12.1309C87.8621 12.1763 87.883 12.2182 87.89 12.2601C88.0995 12.5465 88.6233 12.3335 88.7944 12.749C88.3998 12.8468 88.0786 12.7944 87.8237 12.4801C86.4583 11.911 85.0092 11.6456 83.5915 11.2615C83.2109 11.3837 84.049 11.9214 83.3611 11.9389C83.0224 11.9354 82.6278 12.0471 82.3519 11.911C80.6165 11.045 78.7274 10.7202 76.8802 10.2558C72.9902 9.27809 69.0305 8.67749 65.0742 8.06292C62.368 7.6439 59.6618 7.19345 56.9452 6.88268C53.4358 6.48111 49.9125 6.13542 46.3823 6.03415C39.6919 5.84559 33.0085 6.02368 26.339 6.57539C22.3653 6.90363 18.4055 7.38201 14.5121 8.23403C10.5628 9.10001 6.47382 9.40729 2.74103 11.1462C2.56294 11.251 2.38485 11.3557 2.20327 11.4605C2.0636 11.5862 1.92393 11.7573 1.71791 11.6141C1.69347 11.5967 1.79822 11.3872 1.84361 11.265C1.3757 11.2335 1.08937 11.6141 0.701775 11.7643C0.499252 11.8411 0.223389 11.9179 0.132599 11.6246C0.087204 11.478 -0.139771 11.1846 0.13958 11.1218L0.136101 11.1148Z"
              fill="#1EB28F" />
            <path d="M50.6284 0.32464H49.3469C49.6996 0.177982 50.0453 0.160523 50.6284 0.32464Z" fill="#23D0A6" />
            <path
              d="M38.1313 0.527467C38.0196 0.541434 37.9113 0.520483 37.8555 0.40176C37.8415 0.237643 37.9672 0.234151 38.0755 0.220183C38.1872 0.206216 38.3164 0.220183 38.3443 0.34589C38.3827 0.506516 38.2361 0.5135 38.1313 0.527467Z"
              fill="#23D0A6" />
            <path
              d="M58.7402 1.01292C58.4993 0.950068 58.2584 0.883722 57.8708 0.782459C58.2933 0.712621 58.5621 0.625325 58.7402 1.01292Z"
              fill="#23D0A6" />
            <path
              d="M46.77 0.359765C46.4452 0.359765 46.1205 0.359765 45.7923 0.359765C44.8076 0.359765 43.8229 0.359765 42.8382 0.356273H40.984C40.4043 0.352781 39.8247 0.352781 39.2485 0.352781V0.230566C39.8282 0.230566 40.4078 0.230566 40.984 0.230566C41.5531 0.220091 42.1258 0.209615 42.695 0.19914C44.0044 -0.0662417 45.3104 -0.0627499 46.6198 0.195648C46.6687 0.206123 46.7176 0.213107 46.7665 0.220091C47.1157 0.234058 47.4753 0.132794 47.856 0.289928C47.4753 0.447062 47.1157 0.349289 46.7665 0.359765H46.77Z"
              fill="#23D0A6" />
            <path
              d="M35.5156 0.446907C35.7042 0.345643 35.8822 0.366594 36.0708 0.481825C35.8962 0.481825 35.7042 0.638959 35.5156 0.446907Z"
              fill="#23D0A6" />
            <path
              d="M29.485 1.15882C29.4431 1.17278 29.3768 1.09596 29.3209 1.06105C29.3628 1.00518 29.4047 0.949306 29.4606 0.875977C29.5339 0.931846 29.5863 0.970257 29.6387 1.00867C29.5863 1.06105 29.5444 1.14136 29.485 1.15882Z"
              fill="#23D0A6" />
          </g>
          <defs>
            <clipPath id="clip0_1498_68672">
              <rect width="92" height="12.7802" fill="white" transform="matrix(-1 0 0 1 92 0)" />
            </clipPath>
          </defs>
        </svg>
      </div>
      <div class="flex flex-col items-center justify-center mt-4">
        <img src="/public/homeImg/lectures.svg" alt="Lectures Image" />
        <img src="/public/homeImg/activities.svg" alt="Lectures Image" />
        <img src="/public/homeImg/categories.svg" alt="Lectures Image" />
        <img src="/public/homeImg/specialLectures.svg" alt="Lectures Image" />
        <img src="/public/homeImg/practice.svg" alt="Lectures Image" />
      </div>
    </div>
    {{-- knowledge --}}
    <div class="bg-[#ffffff]  py-4 mt-10 md:mt-20">
      <div class="flex flex-col items-center justify-center">
        <p>အထွေထွေဗဟုသုတ သင်ကြားပေးမှုများ</p>
        <svg xmlns="http://www.w3.org/2000/svg" width="92" height="13" viewBox="0 0 92 13" fill="none">
          <g clipPath="url(#clip0_1498_68672)">
            <path
              d="M0.136101 11.1148C1.25 10.8704 1.35475 9.37936 2.52103 9.2327C2.64674 8.70193 3.15656 8.61813 3.5267 8.3737C3.77811 8.15022 4.02952 7.92674 4.38569 8.19212V8.2026C4.43108 7.6439 4.93042 7.85341 5.22025 7.71025C5.38436 7.74167 5.35294 7.33662 5.59387 7.54613C6.27129 6.88617 7.1268 7.00489 7.95437 7.01537C8.01024 6.86172 7.75185 6.51254 8.05563 6.56143C9.13113 6.73253 9.95171 5.81766 10.9993 5.93987C11.1494 5.95733 11.331 5.97479 11.4008 5.75131C11.558 5.25198 11.6173 5.18563 12.0224 5.41959C12.5427 5.71989 12.9093 5.65005 13.2236 5.1577C13.1328 5.10881 12.9687 5.06691 12.9652 5.01453C12.9547 4.82946 13.1084 4.81899 13.2515 4.83295C14.4527 4.37203 15.7272 4.21839 16.9773 3.94602C16.8586 3.85873 16.7399 3.76794 16.5932 3.65969C16.9145 3.56192 17.124 3.70159 17.3405 3.80635C18.0773 3.66667 18.8909 3.71207 19.5473 3.45367C20.5949 3.04163 21.6739 2.81815 22.7459 2.61912C26.0492 2.00106 29.3874 1.63092 32.7431 1.36903C36.4968 1.07222 40.2506 0.866203 44.0113 0.764939C47.2937 0.67415 50.5725 0.810333 53.8549 1.01984C55.9465 1.15254 58.0416 1.26427 60.1332 1.43887C62.0712 1.59949 64.0092 1.76361 65.9262 2.10232C67.6582 2.40611 69.4216 2.52484 71.1291 2.96132C71.4329 2.9264 71.7402 2.86005 71.9986 3.10099C72.2884 2.97878 72.5642 2.99624 72.8855 3.02417C73.7096 3.09401 74.2578 3.9146 75.1203 3.79587C76.6707 3.58287 78.0604 4.26029 79.5095 4.58154C82.8966 5.33578 86.0393 6.79189 89.2379 8.08388C89.4858 8.18514 89.5836 8.4156 89.6464 8.57972C89.9432 9.34444 90.0864 9.52601 90.907 9.93107C91.2946 10.1231 91.7695 10.2069 92.0034 10.6574C91.539 10.9542 91.2492 10.584 90.8965 10.4688C90.6975 10.406 90.4076 10.1196 90.2296 10.591C90.0445 11.0834 90.5089 10.9228 90.6521 11.0694C90.7987 11.2231 91.2352 10.9612 91.2073 11.3976C91.1898 11.7049 90.8302 11.684 90.6591 11.8586C90.5019 12.0192 90.1946 11.8621 90.0585 12.103C90.2086 12.1659 90.3553 12.2497 90.5159 12.2811C90.7149 12.3195 90.9524 12.3265 90.8651 12.6023C90.7533 12.9515 90.5857 12.6582 90.4426 12.6023C90.233 12.5185 90.02 12.4382 89.8105 12.3579C89.7721 12.3474 89.7302 12.33 89.6883 12.309C88.749 11.8935 87.8027 11.4919 86.8739 11.0554C86.626 10.9402 86.5387 10.9856 86.4269 11.2056C86.2838 11.4884 86.5282 11.443 86.6469 11.5059C87.0415 11.7154 87.4326 11.9249 87.8272 12.1309C87.8621 12.1763 87.883 12.2182 87.89 12.2601C88.0995 12.5465 88.6233 12.3335 88.7944 12.749C88.3998 12.8468 88.0786 12.7944 87.8237 12.4801C86.4583 11.911 85.0092 11.6456 83.5915 11.2615C83.2109 11.3837 84.049 11.9214 83.3611 11.9389C83.0224 11.9354 82.6278 12.0471 82.3519 11.911C80.6165 11.045 78.7274 10.7202 76.8802 10.2558C72.9902 9.27809 69.0305 8.67749 65.0742 8.06292C62.368 7.6439 59.6618 7.19345 56.9452 6.88268C53.4358 6.48111 49.9125 6.13542 46.3823 6.03415C39.6919 5.84559 33.0085 6.02368 26.339 6.57539C22.3653 6.90363 18.4055 7.38201 14.5121 8.23403C10.5628 9.10001 6.47382 9.40729 2.74103 11.1462C2.56294 11.251 2.38485 11.3557 2.20327 11.4605C2.0636 11.5862 1.92393 11.7573 1.71791 11.6141C1.69347 11.5967 1.79822 11.3872 1.84361 11.265C1.3757 11.2335 1.08937 11.6141 0.701775 11.7643C0.499252 11.8411 0.223389 11.9179 0.132599 11.6246C0.087204 11.478 -0.139771 11.1846 0.13958 11.1218L0.136101 11.1148Z"
              fill="#1EB28F" />
            <path d="M50.6284 0.32464H49.3469C49.6996 0.177982 50.0453 0.160523 50.6284 0.32464Z" fill="#23D0A6" />
            <path
              d="M38.1313 0.527467C38.0196 0.541434 37.9113 0.520483 37.8555 0.40176C37.8415 0.237643 37.9672 0.234151 38.0755 0.220183C38.1872 0.206216 38.3164 0.220183 38.3443 0.34589C38.3827 0.506516 38.2361 0.5135 38.1313 0.527467Z"
              fill="#23D0A6" />
            <path
              d="M58.7402 1.01292C58.4993 0.950068 58.2584 0.883722 57.8708 0.782459C58.2933 0.712621 58.5621 0.625325 58.7402 1.01292Z"
              fill="#23D0A6" />
            <path
              d="M46.77 0.359765C46.4452 0.359765 46.1205 0.359765 45.7923 0.359765C44.8076 0.359765 43.8229 0.359765 42.8382 0.356273H40.984C40.4043 0.352781 39.8247 0.352781 39.2485 0.352781V0.230566C39.8282 0.230566 40.4078 0.230566 40.984 0.230566C41.5531 0.220091 42.1258 0.209615 42.695 0.19914C44.0044 -0.0662417 45.3104 -0.0627499 46.6198 0.195648C46.6687 0.206123 46.7176 0.213107 46.7665 0.220091C47.1157 0.234058 47.4753 0.132794 47.856 0.289928C47.4753 0.447062 47.1157 0.349289 46.7665 0.359765H46.77Z"
              fill="#23D0A6" />
            <path
              d="M35.5156 0.446907C35.7042 0.345643 35.8822 0.366594 36.0708 0.481825C35.8962 0.481825 35.7042 0.638959 35.5156 0.446907Z"
              fill="#23D0A6" />
            <path
              d="M29.485 1.15882C29.4431 1.17278 29.3768 1.09596 29.3209 1.06105C29.3628 1.00518 29.4047 0.949306 29.4606 0.875977C29.5339 0.931846 29.5863 0.970257 29.6387 1.00867C29.5863 1.06105 29.5444 1.14136 29.485 1.15882Z"
              fill="#23D0A6" />
          </g>
          <defs>
            <clipPath id="clip0_1498_68672">
              <rect width="92" height="12.7802" fill="white" transform="matrix(-1 0 0 1 92 0)" />
            </clipPath>
          </defs>
        </svg>
        <div
          class="border border-green-200 bg-green-200/20 flex justify-center items-center text-green-200 relative mt-4 rounded-md">
          <div class=" flex divide-x-1 divide-gray-500 items-stretch text-xs">
            <button class="px-3 md:px-10 md:py-2 py-4">ကျန်းမာရေး</button>
            <button class="px-3 md:px-10 md:py-2 py-4">လူမှုရေး</button>
            <button class="px-3 md:px-10 md:py-2 py-4">အနုပညာနှင့် အားကစား</button>
            <button class="px-3 md:px-10 md:py-2 py-4 text-white bg-green-200 rounded-r-md">
              သိပံနှင့် နည်းပညာ
            </button>
          </div>
          <IoCaretDownSharp class="text-green-200 absolute top-8 right-18 text-2xl" />
        </div>
      </div>

      <div class="my-10">
        @php
          $books = [
            ['image_url' => '/public/homeImg/book1.png'],
            ['image_url' => '/public/homeImg/book2.png'],
            ['image_url' => '/public/homeImg/book3.png'],
            // Add more books as needed
          ];
        @endphp
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap:4 md:gap-10">
          @foreach($books as $index => $book)
            <div key="{{ $index }}"
              class="flex justify-center md:justify-between gap-4 md:space-y-0 my-4 md:my-0 space-y-4 items-center {{ $loop->last ? 'border border-[#0E96FD] shadow-md p-2 rounded-md' : '' }}">
              <div class="text-end">
                <div class="bg-green/15 rounded-sm px-3 py-1 w-fit">
                  <p class="text-[#0E96FD]">သင်ထောက်ကူစာအုပ်များ</p>
                </div>
                <p>Title of Books</p>
                <div class="flex justify-end">
                  <i class="far fa-star text-gray-500"></i>
                  <i class="fas fa-star text-yellow-400"></i> <!-- Solid star -->
                  <i class="fas fa-star text-yellow-400"></i>
                  <i class="fas fa-star text-yellow-400"></i>
                  <i class="fas fa-star text-yellow-400"></i>
                </div>
                <div class="w-full h-0.5 bg-gray-200 my-4"></div>
                <a href="" class="text-green-200 outline-none">
                  ပိုမိုကြည့်ရှုရန်
                </a>
              </div>
              <!-- image -->
              <div>
                <img src="{{ $book['image_url'] }}" alt="Book cover">
              </div>
            </div>
          @endforeach
        </div>
      </div>
    </div>
    <div
      class="border border-green-200 bg-green-200/20 py-2 px-4 flex justify-center items-center rounded-md w-fit md:mx-auto mb-5 mx-2 md:my-10 text-xs md:text-lg text-green-200">
      ကလေးငယ်များ၏အထွေထွေဗဟုသုတများနှင့် ကိုယ့်ကျင့်တရားများ
      တိုးတက်ကောင်းမွန်စေရန် ရည်ရွယ်သင်ကြားပေးခြင်း
    </div>
  </div>
  </div>

  {{-- apply School --}}
  <div>
    <img src="/public/homeImg/applySchool.svg" alt="" />
  </div>
  {{-- special lectures --}}
  <div class="max-w-[1200px] mx-auto">
    <div class="mt-10">
      @php
        $lectures = [
          [
            'img' => '/public/homeImg/IT.png',
            'title' => 'IT နည်းပညာများ',
            'text' => 'ခေတ်မှီတိုးတက်သော အနာဂါတ်',
            'description' => 'နည်းပညာများအား မှန်ကန်စွာ အသုံးချနိုင်ရနိုင် နှင့် ပိုမိုအသိညဏ်ကြွယ်၀သော ပညာရပ်များ'
          ],
          [
            'img' => '/public/homeImg/knowledge.jpg',
            'title' => 'အတွေးအခေါ်များ',
            'text' => 'မေးခွန်းများနှင့် ဗဟုသုတများ',
            'description' => 'ပိုမိုရင့်သန်ထက်မြတ်သော အတွေးအခေါ်များ ဖြစ်ပေါ်စေနိုင်သော အထွေထွေဗဟုသုတများ'
          ],
          [
            'img' => '/public/homeImg/IQtest.png',
            'title' => 'ဖြတ်ထိုးညဏ်စမ်းများ',
            'text' => 'ညဏ်ရည်အဆင့်မြှင့်ခြင်း',
            'description' => 'ညဏ်ရည်မြင့်မားလာစေရန် ရလဒ်များဖြင့် စနစ်တကျ လေ့ကျင့်သင်ကြားခြင်း'
          ],
          [
            'img' => '/public/homeImg/hobby.png',
            'title' => 'ဝါသနာနှင့်တွဲဘက်ပညာရပ်များ',
            'text' => 'စိတ်ပါဝင်စားသော ဝါသနာများ',
            'description' => 'ကျောင်းသားများ၏ ဝါသနာအလိုက် အဖွဲ့အစည်းဖြင့် ပူးပေါင်း သင်ကြားပေးခြင်း'
          ]
        ];
      @endphp

      <div class="flex flex-col justify-center items-center">
        <p class="text-lg md:text-3xl font-bold">ညဏ်ရည်ညဏ်စွမ်း လေ့ကျင့်သင်ကြားမှုများ</p>
        <svg xmlns="http://www.w3.org/2000/svg" width="92" height="14" viewBox="0 0 92 14" fill="none">
          <!-- Your SVG path data remains the same -->
          <g clip-path="url(#clip0_1498_68237)">
            <path
              d="M91.8639 11.4312C90.75 11.1868 90.6452 9.69576 89.479 9.5491C89.3533 9.01834 88.8434 8.93454 88.4733 8.69011C88.2219 8.46663 87.9705 8.24315 87.6143 8.50853V8.519C87.5689 7.96031 87.0696 8.16982 86.7798 8.02665C86.6156 8.05808 86.6471 7.65302 86.4061 7.86254C85.7287 7.20257 84.8732 7.3213 84.0456 7.33177C83.9898 7.17813 84.2482 6.82895 83.9444 6.87783C82.8689 7.04893 82.0483 6.13407 81.0007 6.25628C80.8506 6.27374 80.669 6.2912 80.5992 6.06772C80.442 5.56838 80.3827 5.50204 79.9776 5.73599C79.4573 6.03629 79.0907 5.96646 78.7764 5.4741C78.8672 5.42522 79.0313 5.38332 79.0348 5.33094C79.0453 5.14587 78.8916 5.13539 78.7485 5.14936C77.5473 4.68844 76.2728 4.53479 75.0227 4.26243C75.1414 4.17513 75.2601 4.08434 75.4068 3.9761C75.0855 3.87832 74.876 4.018 74.6595 4.12275C73.9227 3.98308 73.1091 4.02847 72.4527 3.77008C71.4051 3.35804 70.3261 3.13456 69.2541 2.93552C65.9508 2.31746 62.6126 1.94733 59.2569 1.68544C55.5032 1.38863 51.7494 1.18261 47.9887 1.08134C44.7063 0.990557 41.4275 1.12674 38.1451 1.33625C36.0535 1.46894 33.9584 1.58068 31.8668 1.75527C29.9288 1.9159 27.9908 2.08002 26.0738 2.41873C24.3418 2.72252 22.5784 2.84124 20.8709 3.27772C20.5671 3.24281 20.2598 3.17646 20.0014 3.4174C19.7116 3.29518 19.4358 3.31264 19.1145 3.34058C18.2904 3.41041 17.7422 4.231 16.8797 4.11228C15.3293 3.89928 13.9396 4.5767 12.4905 4.89795C9.10335 5.65219 5.96068 7.10829 2.76213 8.40028C2.51421 8.50155 2.41644 8.73201 2.35359 8.89613C2.05678 9.66084 1.91361 9.84242 1.09303 10.2475C0.705429 10.4395 0.230537 10.5233 -0.00341797 10.9738C0.460999 11.2706 0.750824 10.9005 1.1035 10.7852C1.30254 10.7224 1.59236 10.436 1.77045 10.9074C1.95552 11.3998 1.4911 11.2392 1.34793 11.3858C1.20127 11.5395 0.764791 11.2776 0.792726 11.7141C0.810185 12.0213 1.16985 12.0004 1.34095 12.175C1.49808 12.3356 1.80537 12.1785 1.94155 12.4194C1.7914 12.4823 1.64474 12.5661 1.48411 12.5975C1.28508 12.6359 1.04763 12.6429 1.13493 12.9187C1.24667 13.2679 1.41428 12.9746 1.55744 12.9187C1.76695 12.8349 1.97996 12.7546 2.18947 12.6743C2.22788 12.6638 2.26978 12.6464 2.31168 12.6254C3.25099 12.2099 4.19729 11.8083 5.12612 11.3719C5.37405 11.2566 5.46134 11.302 5.57308 11.522C5.71625 11.8048 5.47182 11.7595 5.35309 11.8223C4.95851 12.0318 4.56743 12.2413 4.17285 12.4473C4.13793 12.4927 4.11698 12.5346 4.10999 12.5765C3.90048 12.8629 3.3767 12.6499 3.2056 13.0654C3.60018 13.1632 3.92143 13.1108 4.17634 12.7965C5.54165 12.2274 6.99078 11.962 8.40847 11.5779C8.78908 11.7001 7.95104 12.2378 8.63893 12.2553C8.97764 12.2518 9.37222 12.3635 9.64808 12.2274C11.3835 11.3614 13.2726 11.0366 15.1198 10.5722C19.0098 9.5945 22.9695 8.9939 26.9258 8.37933C29.632 7.96031 32.3382 7.50986 35.0548 7.19908C38.5642 6.79752 42.0875 6.45182 45.6177 6.35056C52.3081 6.162 58.9915 6.34009 65.661 6.8918C69.6347 7.22003 73.5945 7.69842 77.4879 8.55043C81.4372 9.41641 85.5262 9.7237 89.259 11.4626C89.4371 11.5674 89.6152 11.6722 89.7967 11.7769C89.9364 11.9026 90.0761 12.0737 90.2821 11.9306C90.3065 11.9131 90.2018 11.7036 90.1564 11.5814C90.6243 11.5499 90.9106 11.9306 91.2982 12.0807C91.5007 12.1575 91.7766 12.2343 91.8674 11.941C91.9128 11.7944 92.1398 11.5011 91.8604 11.4382L91.8639 11.4312Z"
              fill="#23D0A6" />
            <path d="M41.3716 0.642023H42.6531C42.3004 0.495365 41.9547 0.477906 41.3716 0.642023Z" fill="#23D0A6" />
            <path
              d="M53.8687 0.842897C53.9804 0.856864 54.0887 0.835913 54.1445 0.71719C54.1585 0.553072 54.0328 0.549581 53.9245 0.535613C53.8128 0.521646 53.6836 0.535613 53.6557 0.66132C53.6173 0.821946 53.7639 0.828929 53.8687 0.842897Z"
              fill="#23D0A6" />
            <path
              d="M33.2598 1.32835C33.5007 1.2655 33.7416 1.19915 34.1292 1.09789C33.7067 1.02805 33.4379 0.940755 33.2598 1.32835Z"
              fill="#23D0A6" />
            <path
              d="M45.23 0.675195C45.5548 0.675195 45.8795 0.675195 46.2077 0.675195C47.1924 0.675195 48.1771 0.675195 49.1618 0.671703H51.016C51.5957 0.668211 52.1753 0.668211 52.7515 0.668211V0.545996C52.1718 0.545996 51.5922 0.545996 51.016 0.545996C50.4469 0.53552 49.8742 0.525045 49.305 0.514569C47.9956 0.249188 46.6896 0.25268 45.3802 0.511077C45.3313 0.521553 45.2824 0.528537 45.2335 0.53552C44.8843 0.549488 44.5247 0.448224 44.144 0.605358C44.5247 0.762491 44.8843 0.664719 45.2335 0.675195H45.23Z"
              fill="#23D0A6" />
            <path
              d="M56.4844 0.764289C56.2958 0.663026 56.1178 0.683977 55.9292 0.799208C56.1038 0.799208 56.2958 0.956342 56.4844 0.764289Z"
              fill="#23D0A6" />
            <path
              d="M62.515 1.4762C62.5569 1.49017 62.6232 1.41335 62.6791 1.37843C62.6372 1.32256 62.5953 1.26669 62.5394 1.19336C62.4661 1.24923 62.4137 1.28764 62.3613 1.32605C62.4137 1.37843 62.4556 1.45874 62.515 1.4762Z"
              fill="#23D0A6" />
          </g>
          <defs>
            <clipPath id="clip0_1498_68237">
              <rect width="92" height="12.7802" fill="white" transform="translate(0 0.316406)" />
            </clipPath>
          </defs>
        </svg>
      </div>

      <div class="grid grid-cols-2 mx-2 md:mx-0 lg:grid-cols-4 gap-2 mt-6">
        @foreach($lectures as $index => $lecture)
          <div class="flex flex-col justify-center items-end gap-2 my-1 md:my-0 text-xs">
            <img src="{{ $lecture['img'] }}" alt="{{ $lecture['title'] }}" class="w-full h-auto">
            <p class="text-[#0E96FD]">{{ $lecture['title'] }}</p>
            <p class="font-bold">{{ $lecture['text'] }}</p>
            <p class="text-right text-gray-600">{{ $lecture['description'] }}</p>
          </div>
        @endforeach
      </div>

      <div
        class="w-fit md:mx-auto border border-green-200 bg-green-200/20 py-2 flex justify-center items-center rounded-md px-4 my-10 text-green-200 text-xs md:text-lg mx-2">
        ကလေးငယ်များ၏အထွေထွေဗဟုသုတများနှင့် ကိုယ့်ကျင့်တရားများ
        တိုးတက်ကောင်းမွန်စေရန် ရည်ရွယ်သင်ကြားပေးခြင်း
      </div>
    </div>
  </div>
  {{-- top footer --}}
  <div>
    <img src="public/homeImg/topFooter.svg" alt="" />
  </div>
  {{-- footer --}}
  <div class=" ">
    <div class="w-[100%] bg-white">
      <footer class=" w-full md:max-w-[1200px] mx-auto">
        <div class="max-w-6xl mx-auto px-4 py-10 grid grid-cols-2 md:grid-cols-4 gap-6">
          <div>
            <h3 class="font-bold mb-4">Company Info</h3>
            <ul class="space-y-2 text-gray-600 font-bold text-xs md:text-sm ">
              <li>About Us</li>
              <li>Carrier</li>
              <li>We are hiring</li>
              <li>Blog</li>
            </ul>
          </div>

          <div>
            <h3 class="font-bold mb-4">Legal</h3>
            <ul class="space-y-2  text-gray-600 font-bold text-xs md:text-sm">
              <li>About Us</li>
              <li>Carrier</li>
              <li>We are hiring</li>
              <li>Blog</li>
            </ul>
          </div>

          <div>
            <h3 class="font-bold mb-4">Features</h3>
            <ul class="space-y-2  text-gray-600 font-bold text-xs md:text-sm">
              <li>Business Marketing</li>
              <li>User Analytic</li>
              <li>Live Chat</li>
              <li>Unlimited Support</li>
            </ul>
          </div>

          <div>
            <h3 class="font-bold mb-4">Get In Touch</h3>
            <ul class="space-y-3  text-gray-600 font-bold text-xs md:text-sm">
              <li class="flex items-center space-x-2">
                <i class="fa-solid fa-phone text-green-100"></i>
                <span>(480) 555-0103</span>
              </li>
              <li class="flex items-center space-x-2">
                <i class="fa-solid fa-location-dot text-green-100"></i>
                <span>4517 Washington Ave. Manchester, Kentucky 39495</span>
              </li>
              <li class="flex items-center space-x-2">
                <i class="fa-solid fa-envelope text-green-100"></i>
                <span>debra.holt@example.com</span>
              </li>
            </ul>
          </div>
        </div>

      </footer>
      <div class=" bg-[#FAFAFA] py-4 w-full mb-10">
        <div
          class="max-w-[1200px] mx-auto px-4 flex flex-col md:flex-row justify-between items-center text-gray-600 text-xs">
          <p class="mb-2 font-bold">
            © 2025 Top One Private School. All Rights Reserved.
          </p>
          <div class="flex space-x-4 text-green-100 text-lg">
            <i class="fa-brands fa-facebook"></i>
            <i class="fa-brands fa-instagram"></i>
            <i class="fa-brands fa-twitter"></i>
          </div>
        </div>
      </div>
    </div>
  </div>
</body>
<!-- Script to toggle mobile menu -->
{{--
<script>
  const btn = document.getElementById('menu-btn');
  const menu = document.getElementById('mobile-menu');

  btn.addEventListener('click', () => {
    menu.classList.toggle('hidden');
  });
</script> --}}
<script>
  const menuBtn = document.getElementById('menu-btn');
  const mobileMenu = document.getElementById('mobile-menu');
  const closeBtn = document.getElementById('close-btn');
  const overlay = document.getElementById('overlay');

  menuBtn.addEventListener('click', () => {
    mobileMenu.classList.remove('translate-x-full');
    overlay.classList.remove('hidden');
  });

  closeBtn.addEventListener('click', () => {
    mobileMenu.classList.add('translate-x-full');
    overlay.classList.add('hidden');
  });

  overlay.addEventListener('click', () => {
    mobileMenu.classList.add('translate-x-full');
    overlay.classList.add('hidden');
  });
</script>

</html>