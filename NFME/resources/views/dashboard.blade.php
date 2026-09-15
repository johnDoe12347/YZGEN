@extends('layouts.app')
@php
    $isEnableServer = env('IS_ENABLE_SERVER', false);
@endphp
@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-3 mx-auto">
                    <div class="col ps-4">
                        <div class="row dashboard mx-auto">
                            <div class="d-flex flex-wrap flex-md-nowrap justify-content-between align-items-center mb-3">
                                <div>
                                    <p class="fs-5 fw-bolder mobile-font-12">@lang('localizationkeys.Summary')</p>
                                    <p class="mobile-font-12">@lang('localizationkeys.DAE')</p>
                                </div>
                                <div>
                                    <p class="mobile-font-12">@lang('localizationkeys.LatestUpdateDate'):
                                        <strong>{{ \App\Helpers\NumberHelper::formatByLocale(\Carbon\Carbon::parse($latestDate)->format('d-m-Y')) }}</strong>
                                    </p>
                                </div>
                            </div>
                            <div class="col-12 col-md-6 col-lg-3 my-2">
                                <a href="{{ route('student.list') }}"
                                    style="outline: none; text-decoration: none; color: black;">
                                    <div class="d-flex   p-3" style="background-color: #4DC152; border-radius: 14px;">
                                        <!-- Left Icon Box -->
                                        @if ($isEnableServer)
                                            {{-- Server --}}
                                            <img src="public/dashboardImg/Total-students.svg" class="bg-white"
                                                style="width: 50px; height: 50px; border-radius: 10px;" />
                                        @else
                                            {{-- local --}}
                                            <img src="dashboardImg/Total-students.svg" class="bg-white"
                                                style="width: 50px; height: 50px; border-radius: 10px;" />
                                        @endif
                                        <!-- Text -->
                                        <div class="ms-2">
                                            <p class="m-0 fw-bold" style="font-size: 13px; color: #fff;">
                                                @lang('localizationkeys.TotalStudents')
                                            </p>
                                            <p class="m-0" style="font-size: 20px; color: #fff;">
                                                {{ \App\Helpers\NumberHelper::formatByLocale($studentData)}}
                                                <span style="font-size: 12px">@lang('localizationkeys.StudentTotal')</span>
                                            </p>
                                        </div>
                                        <!-- Action menu icon -->
                                        {{-- <div class="ms-auto">
                                            <img src="/public/dashboardImg/ActionIcon.svg"
                                                style="width: 22px; cursor: pointer;" />
                                        </div> --}}
                                    </div>
                                </a>
                            </div>
                            <div class="col-12 col-md-6 col-lg-3 my-2">
                                <a href="{{ route('student.list', ['school_organization' => 'ဦးစီးဌာန']) }}"
                                    style="outline: none; text-decoration: none; color: black;">
                                    <div class="d-flex p-3 " style="background-color: #cddeff; border-radius: 14px;">
                                        <!-- Left Icon -->
                                        @if ($isEnableServer)
                                            <img src="public/dashboardImg/Department.svg"
                                                style="width: 50px; height: 50px; border-radius: 10px;" class="bg-white" />
                                        @else
                                            <img src="dashboardImg/Department.svg"
                                                style="width: 50px; height: 50px; border-radius: 10px;" class="bg-white" />
                                        @endif
                                        <!-- Text -->
                                        <div class="ms-2">
                                            <p class="m-0 fw-bold" style="font-size: 13px;">
                                                @lang('localizationkeys.Department')
                                            </p>
                                            <p class="m-0" style="font-size: 20px;">
                                                {{ \App\Helpers\NumberHelper::formatByLocale($schoolOrganizationCounts1)}}
                                                <span style="font-size: 12px">@lang('localizationkeys.StudentTotal')</span>
                                            </p>
                                        </div>
                                    </div>
                                </a>
                            </div>

                            <div class="col-12 col-md-6 col-lg-3 my-2">
                                <a href="{{ route('student.list', ['school_organization' => 'တိုင်းဒေသကြီးအစိုးရ']) }}"
                                    style="outline: none; text-decoration: none; color: black;">
                                    <div class="d-flex p-3 " style="background-color:#ffb8d9 ; border-radius: 14px;">
                                        <!-- Left Icon -->
                                        @if ($isEnableServer)
                                            <img src="public/dashboardImg/Region.svg"
                                                style="width: 50px; height: 50px; border-radius: 10px;" class="bg-white" />
                                        @else
                                            <img src="dashboardImg/Region.svg"
                                                style="width: 50px; height: 50px; border-radius: 10px;" class="bg-white" />
                                        @endif
                                        <!-- Text -->
                                        <div class="ms-2">
                                            <p class="m-0 fw-bold" style="font-size: 13px;">
                                                @lang('localizationkeys.RegionalGovernment')
                                            </p>
                                            <p class="m-0" style="font-size: 20px;">
                                                {{ \App\Helpers\NumberHelper::formatByLocale($schoolOrganizationCounts2)}}
                                                <span style="font-size: 12px">@lang('localizationkeys.StudentTotal')</span>
                                            </p>
                                        </div>
                                    </div>
                                </a>
                            </div>

                            <div class="col-12 col-md-6 col-lg-3 my-2">
                                <a href="{{ route('student.list', ['school_organization' => 'ကိုယ်ထူကိုယ်ထ']) }}"
                                    style="outline: none; text-decoration: none; color: black;">
                                    <div class="d-flex p-3 " style="background-color:  #ffd365; border-radius: 14px;">
                                        <!-- Left Icon -->
                                        @if ($isEnableServer)
                                            <img src="public/dashboardImg/Self-Reliance.svg"
                                                style="width: 50px; height: 50px; border-radius: 10px;" class="bg-white" />
                                        @else
                                            <img src="dashboardImg/Self-Reliance.svg"
                                                style="width: 50px; height: 50px; border-radius: 10px;" class="bg-white" />
                                        @endif
                                        <!-- Text -->
                                        <div class="ms-2">
                                            <p class="m-0 fw-bold" style="font-size: 13px;">
                                                @lang('localizationkeys.SelfReliance')
                                            </p>
                                            <p class="m-0" style="font-size: 20px;">
                                                {{ \App\Helpers\NumberHelper::formatByLocale($schoolOrganizationCounts3)}}
                                                <span style="font-size: 12px">@lang('localizationkeys.StudentTotal')</span>
                                            </p>
                                        </div>
                                    </div>
                                </a>
                            </div>
                        </div>
                    </div>
                </div>

                {{-- chart --}}
                <!-- Charts Row -->
                <div class="row mt-4">

                    <!-- Donut Chart Card -->
                    <div class="col-lg-5 mb-4">
                        <div class="p-3 shadow-sm bg-white rounded-4 chart-box">
                            <p class="fw-bold mb-1">@lang('localizationkeys.StudentPercentage')</p>
                            {{-- <p class="text-muted" style="font-size: 13px;">@lang('localizationkeys.OrganizationAndStudents')
                            </p> --}}
                            <div class="d-flex align-items-center my-auto" style="height: 250px">
                                <!-- Donut Chart Canvas -->
                                <div class="donut-wrapper">
                                    <canvas id="donutChart"></canvas>
                                </div>

                                <!-- Legend -->
                                <div class="ms-4">
                                    <div class="d-flex align-items-center mb-2">
                                        <span
                                            style="width:8px;height:30px;background:#dbe6ff;border-radius:10%;display:inline-block;"></span>
                                        <div class="ms-2">
                                            <strong>@lang('localizationkeys.Department')</strong>
                                            <p class="m-0 text-muted" style="font-size:12px;">
                                                {{\App\Helpers\NumberHelper::formatByLocale($percentageOrg1)}}% |
                                                {{ \App\Helpers\NumberHelper::formatByLocale($schoolOrganizationCounts1)}}
                                                @lang('localizationkeys.StudentTotal')
                                            </p>
                                        </div>
                                    </div>

                                    <div class="d-flex align-items-center mb-2">
                                        <span
                                            style="width:8px;height:30px;background:#ffb8d9;border-radius:10%;display:inline-block;"></span>
                                        <div class="ms-2">
                                            <strong>@lang('localizationkeys.RegionalGovernment')</strong>
                                            <p class="m-0 text-muted" style="font-size:12px;">
                                                {{\App\Helpers\NumberHelper::formatByLocale($percentageOrg2)}}% |
                                                {{ \App\Helpers\NumberHelper::formatByLocale($schoolOrganizationCounts2)}}
                                                @lang('localizationkeys.StudentTotal')
                                            </p>
                                        </div>
                                    </div>

                                    <div class="d-flex align-items-center">
                                        <span
                                            style="width:8px;height:30px;background:#ffd88a;border-radius:10%;display:inline-block;"></span>
                                        <div class="ms-2">
                                            <strong>@lang('localizationkeys.SelfReliance')</strong>
                                            <p class="m-0 text-muted" style="font-size:12px;">
                                                {{\App\Helpers\NumberHelper::formatByLocale($percentageOrg3)}}% |
                                                {{ \App\Helpers\NumberHelper::formatByLocale($schoolOrganizationCounts3)}}
                                                @lang('localizationkeys.StudentTotal')
                                            </p>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- Bar Chart Card -->
                    <div class="col-lg-7">
                        <div class="p-3 shadow-sm bg-white rounded-4 w-100 chart-box">
                            {{-- <p class="fw-bold mb-1">ကျောင်းသားအရေအတွက် (Demo)</p> --}}
                            <p class="fw-bold mb-3">@lang('localizationkeys.Townships')</p>

                            <canvas id="barChart"></canvas>
                        </div>
                    </div>
                </div>

                {{-- multichart in gruop --}}
                <div class="row mt-mobile">
                    <div class="col-12 col-lg-6 mb-4">
                        <div class="p-3 shadow-sm bg-white rounded-4 w-100 chart-box2">
                            <p class="fw-bold">@lang('localizationkeys.StudentNumberByLevel')</p>
                            <div class="d-flex gap-2 col mb-1">
                                <div class="d-flex  align-item-center">
                                    <div
                                        style="width:6px;height:20px;background:#5B8FF9;border-radius:10%;display:inline-block;">
                                    </div>
                                    <div class="ps-1" style="font-size: 12px">
                                        <p class="m-0">@lang('localizationkeys.Department')</p>
                                    </div>
                                </div>
                                <div class="d-flex  align-item-center">
                                    <span
                                        style="width:6px;height:20px;background:#61DDAA;border-radius:10%;display:inline-block;"></span>
                                    <div class="ps-1" style="font-size: 12px">
                                        <p class="m-0">@lang('localizationkeys.RegionalGovernment')</p>
                                    </div>
                                </div>
                                <div class="d-flex  align-item-center">
                                    <span
                                        style="width:6px;height:20px;background:#65789B;border-radius:10%;display:inline-block;"></span>
                                    <div class="ps-1" style="font-size: 12px">
                                        <p class="m-0">@lang('localizationkeys.SelfReliance')</p>
                                    </div>
                                </div>
                            </div>
                            <canvas id="barChart2"></canvas>
                        </div>
                    </div>
                    {{-- Student Gender Chart --}}
                    <div class="col-12 col-lg-6 ">
                        <div class="bg-white p-3 chart-box2">
                            <div class="d-flex justify-content-between align-items-center">
                                <p class="fw-bold">@lang('localizationkeys.Students')</p>
                                <p class="mobile-font-12">@lang('localizationkeys.LatestUpdateDate'):
                                    <strong>{{ \App\Helpers\NumberHelper::formatByLocale(\Carbon\Carbon::parse($latestDate)->format('d-m-Y')) }}</strong>
                                </p>
                            </div>
                            <canvas id="barChart3" style="width:100%;"></canvas>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        @include('layouts.footer')
    </div>
    </div>
    </div>
    <style>
        @media (max-width:1440px) {
            .chart-box {
                height: 420px !important;
                display: flex;
                flex-direction: column;
            }

            .chart-box2 {
                height: 400px;
                display: flex;
                flex-direction: column;
            }
        }

        @media (max-width: 991px) {
            .mt-mobile {
                margin-top: 30px !important;
            }

            .donut-wrapper {
                width: 250px;
            }

            .chart-box2 {
                height: 420px !important;
            }

            /* Center the main column */
            .col-xs-12,
            .col-sm-12,
            .col-md-12,
            .col-lg-10,
            .col-xl-10,
            .col-xxl-10 {
                margin-left: auto !important;
                margin-right: auto !important;
            }

            /* Center chart cards */
            .chart-box {
                margin-left: auto !important;
                margin-right: auto !important;
            }
        }

        @media (max-width: 575px) {
            .mt-mobile {
                margin-top: 30px !important;
            }

            .mb-mobile {
                margin-bottom: 10px !important;
            }

            .chart-box {
                height: 300px !important;
            }

            .chart-box canvas {
                height: 100% !important;
            }

            .chart-box2 {
                height: 300px !important;
            }

            .donut-wrapper {
                width: 150px !important;
                height: 150px !important;
            }

            #barChart {
                height: 200px !important;
                width: 100% !important;
            }
        }

        .donut-wrapper {
            width: 250px;
            /* height: 250px; */
        }

        #barChart {
            height: 330px;
            width: 100% !important;
        }

        .chart-box {
            height: 500px;
            display: flex;
            flex-direction: column;
        }

        .chart-box2 {
            height: 450px;
            display: flex;
            flex-direction: column;
        }

        #barChart2 {
            height: 500px !important;
        }

        .chart-box canvas {
            height: 100% !important;
        }

        .chart-box2 canvas {
            height: 100% !important;
        }
    </style>
    <!-- Chart.js CDN -->
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            function convertToMyanmarNumber(num) {
                const mmDigits = ['၀', '၁', '၂', '၃', '၄', '၅', '၆', '၇', '၈', '၉'];
                return num.toString().replace(/\d/g, d => mmDigits[d]);
            }
            function formatNumberByLocale(value) {
                if (window.appLocale === 'mm') {
                    return convertToMyanmarNumber(String(value));
                }
                return value; // English locale
            }
            fetch('/dashboard/getStudentpercentageForDonutChart')
                .then(response => response.json())
                .then(data => {
                    const percentageOrg1 = data.percentageOrg1;
                    const percentageOrg2 = data.percentageOrg2;
                    const percentageOrg3 = data.percentageOrg3;
                    const translations = {
                        department: '@lang("localizationkeys.Department")',
                        regionalGovernment: '@lang("localizationkeys.RegionalGovernment")',
                        selfReliance: '@lang("localizationkeys.SelfReliance")'
                    };
                    // DONUT CHART (Demo Data)
                    const donutCtx = document.getElementById('donutChart').getContext('2d');
                    new Chart(donutCtx, {
                        type: 'doughnut',
                        data: {
                            labels: [translations.department, translations.regionalGovernment, translations.selfReliance],
                            datasets: [{
                                data: [percentageOrg1, percentageOrg2, percentageOrg3], // data passing here
                                backgroundColor: ['#dbe6ff', '#ffb8d9', '#ffd88a'],
                                borderWidth: 0,
                                spacing: 5,
                                borderRadius: 10
                            }]
                        },
                        options: {
                            responsive: true,
                            maintainAspectRatio: true,
                            cutout: '65%',
                            plugins: {
                                legend: { display: false },
                                tooltip: {
                                    callbacks: {
                                        label: (ctx) =>
                                            formatNumberByLocale(ctx.parsed) + '%'
                                    }
                                }
                            }
                        }
                    });
                })

            // =========================
            // BAR CHART (Demo Data)
            // =========================
            fetch('/dashboard/townshipChartData')
                .then(response => response.json())
                .then(data => {
                    const twonshipCountOrg1 = data.townshipsCountOrg1;
                    const twonshipCountOrg2 = data.townshipsCountOrg2;
                    const twonshipCountOrg3 = data.townshipsCountOrg3;
                    const maxTownshipCount = Math.max(twonshipCountOrg1, twonshipCountOrg2, twonshipCountOrg3);
                    const formattedTownshipCount = maxTownshipCount <= 10 ? 10 : maxTownshipCount <= 100 ? 100 : maxTownshipCount * 2;
                    const barCtx = document.getElementById('barChart').getContext('2d');
                    const translations = {
                        department: '@lang("localizationkeys.Department")',
                        regionalGovernment: '@lang("localizationkeys.RegionalGovernment")',
                        selfReliance: '@lang("localizationkeys.SelfReliance")'
                    };
                    new Chart(barCtx, {
                        type: 'bar',
                        data: {
                            labels: [translations.department, translations.regionalGovernment, translations.selfReliance],
                            datasets: [{
                                label: 'မြို့နယ်',
                                data: [twonshipCountOrg1, twonshipCountOrg2, twonshipCountOrg3],
                                backgroundColor: ['#dbe6ff', '#ffb8d9', '#ffd88a'],
                                borderWidth: 0,
                                borderRadius: 10,
                                spacing: 5
                            }]
                        },
                        options: {
                            responsive: true,
                            plugins: {
                                legend: { display: false },
                                tooltip: {
                                    callbacks: {
                                        label: function (context) {
                                            return formatNumberByLocale(context.parsed.y) + " မြို့နယ်";
                                        }
                                    }
                                }
                            },
                            scales: {
                                y: {
                                    beginAtZero: true,
                                    grace: '10%', // custom max
                                    ticks: {
                                        stepSize: 1,
                                        font: {
                                            family: "'Noto Sans Myanmar', 'Pyidaungsu', sans-serif",
                                            size: 12
                                        },
                                        callback: function (value) {
                                            return formatNumberByLocale(value);
                                        }
                                    }
                                }
                            }
                        }
                    });
                });

            // multi bar chart
            fetch('/dashboard/multiChartData')
                .then(response => response.json())
                .then(data => {
                    const level1Data = data.level1Data;
                    const level2Data = data.level2Data;
                    const level3Data = data.level3Data;
                    const ctx = document.getElementById('barChart2').getContext('2d');
                    const translations = {
                        level1student: '@lang("localizationkeys.Level1Student")',
                        level2student: '@lang("localizationkeys.Level2Student")',
                        level3student: '@lang("localizationkeys.Level3Student")'
                    };
                    new Chart(ctx, {
                        type: 'bar',
                        data: {
                            labels: [translations.level1student, translations.level2student, translations.level3student],
                            datasets: [
                                { label: 'ဦးစီးဌာန', data: [level1Data.org1Students, level2Data.org1Students, level3Data.org1Students], backgroundColor: '#5B8FF9' },
                                { label: 'တိုင်းဒေသကြီးအစိုးရ', data: [level1Data.org2Students, level2Data.org2Students, level3Data.org2Students], backgroundColor: '#61DDAA' },
                                { label: 'ကိုယ်ထူကိုယ်ထ', data: [level1Data.org3Students, level2Data.org3Students, level3Data.org3Students], backgroundColor: '#65789B' }
                            ]
                        },
                        options: {
                            responsive: true,
                            // maintainAspectRatio: false, // allows using custom height
                            plugins: {
                                legend: { display: false },
                                tooltip: {
                                    callbacks: {
                                        label: function (context) {
                                            return formatNumberByLocale(context.parsed.y) + " ဦး";
                                        }
                                    }
                                }
                            },
                            scales: {
                                x: { stacked: false, barPercentage: 0.4, categoryPercentage: 0.6 },
                                y: {
                                    beginAtZero: true,
                                    min: 0,
                                    ticks: {
                                        stepSize: 1,
                                        precision: 0,
                                        callback: function (value) {
                                            return formatNumberByLocale(value);
                                        },
                                        font: {
                                            family: "'Noto Sans Myanmar', 'Pyidaungsu', sans-serif",
                                            size: 12
                                        }
                                    }
                                }
                            }
                        }
                    });
                });

            // Student Count By Gender Chart
            fetch('/dashboard/studentGenderChartData')
                .then(response => response.json())
                .then(data => {
                    const maleCount = data.maleCount ?? 0;
                    const femaleCount = data.femaleCount ?? 0;
                    const noviceCount = data.noviceCount ?? 0;
                    const nunCount = data.nunCount ?? 0;
                    const maxStudentGenderCount = Math.max(maleCount, femaleCount, noviceCount, nunCount);
                    const formattedStudentGenderCount = maxStudentGenderCount <= 10 ? 10 : maxStudentGenderCount <= 100 ? 100 : maxStudentGenderCount * 2;
                    const canvas = document.getElementById('barChart3');
                    const ctx3 = canvas.getContext('2d');
                    const translations = {
                        male: '@lang("localizationkeys.Male")',
                        female: '@lang("localizationkeys.Female")',
                        novice: '@lang("localizationkeys.Novice")',
                        nun: '@lang("localizationkeys.Nun")'
                    };
                    new Chart(ctx3, {
                        type: 'bar',
                        data: {
                            labels: [
                                translations.male,
                                translations.female,
                                translations.novice,
                                translations.nun
                            ],
                            datasets: [{
                                data: [maleCount, femaleCount, noviceCount, nunCount],
                                backgroundColor: ['#8a5f3d', '#bbb66a', '#FA8072', '#914771'],
                                borderRadius: 10
                            }]
                        },
                        options: {
                            responsive: true,
                            plugins: {
                                legend: { display: false },
                                tooltip: {
                                    callbacks: {
                                        label: function (context) {
                                            return formatNumberByLocale(context.parsed.y) + " ဦး";
                                        }
                                    }
                                }
                            },
                            scales: {
                                y: {
                                    beginAtZero: true,
                                    grace: '10%',
                                    ticks: {
                                        stepSize: 1,
                                        font: {
                                            family: "'Noto Sans Myanmar', 'Pyidaungsu', sans-serif",
                                            size: 12
                                        },
                                        callback: function (value) {
                                            return formatNumberByLocale(value);
                                        }
                                    }
                                }
                            }
                        }
                    });
                });
        });
    </script>

@endsection