@extends('layouts.app')
@section('content')
    <style>
        .student-card {
            border-radius: 12px;
            box-shadow: 0px 4px 8px 4px rgba(0, 0, 0, 0.05);
            background-color: #fff;
        }

        .hostel-card {
            /* border-radius: 16px; */
            width: 100%;
            border-radius: 20px;
            background-color: #369FFF;
            box-shadow: 0 4px 12px rgba(107, 187, 252, 0.05);
        }

        .ferry-card {
            width: 100% border-radius: 20px;
            background-color: #FF993A;
            box-shadow: 0 4px 12px rgba(235, 176, 28, 0.05);
        }

        .bg-image {
            background-image: url("/dashboardIcon/bgImg.png");
            background-size: cover;
            background-position: center;
            background-repeat: no-repeat;
        }

        .border-radius {
            border-radius: 15px
        }

        .bg-white {
            background-color: #fff;
        }

        .btn-bg-color {
            background-color: #F96B6B;
        }

        .text-color-red {
            color: #F96B6B;
        }

        .total-income {
            background-color: #C3EBFA;
            padding: 10px;
            border-radius: 20px
        }

        .w-fit {
            width: fit-content;
        }

        .bg-gray-100 {
            background-color: #EFFFF1;
        }

        .bg-green-light-100 {
            background-color: #F0F7FF;
        }
    </style>

    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            @php
                $cards = [
                    [
                        'title' => 'StudentTitle',
                        'icon' => 'student.svg',
                        'type' => 'gender',
                        'male' => $studentMaleCount,
                        'female' => $studentFemaleCount,
                        'route' => 'student.list',
                    ],
                    [
                        'title' => 'TeacherTitle',
                        'icon' => 'teacher.svg',
                        'type' => 'gender',
                        'male' => $teacherMaleCount,
                        'female' => $teacherFemaleCount,
                        'route' => 'teacher.list',
                    ],
                    [
                        'title' => 'ClassroomTitle',
                        'icon' => 'classRoom.svg',
                        'type' => 'single',
                        'count' => $classroomcount,
                        'route' => 'class.list',
                    ],
                ];
                $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
                $isEnableServer = env('IS_ENABLE_SERVER', false);
                if ($isEnableServer) {
                    $dashboardIconBgPath = $imagePathPrefix . '/dashboardIcon/bgImg.png';
                    $dashboardIconPath = $imagePathPrefix . '/dashboardIcon/';
                    $ferryIconPath = $imagePathPrefix . '/dashboardIcon/ferry.png';
                } else {
                    $dashboardIconBgPath = '/dashboardIcon/bgImg.png';
                    $dashboardIconPath = '/dashboardIcon/';
                    $ferryIconPath = '/dashboardIcon/ferry.png';
                }
            @endphp

            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10 bg-white-10">
                <div class="row">
                    {{-- right side --}}
                    <div class="col-lg-9">
                        <div class="row">
                            @foreach ($cards as $card)
                                <div class="col">
                                    <a href="{{ route($card['route']) }}" class="text-decoration-none text-dark">
                                        <div class="my-4">
                                            <div class=" student-card p-3">
                                                <div class="d-flex align-items-center">
                                                    <div class="me-3 position-relative chart-width">
                                                        <div class="inner-chart-width position-absolute top-50 start-50 translate-middle rounded-circle"
                                                            style="margin-top:3px;
                                                                    background-image: url('{{ asset($dashboardIconBgPath) }}');
                                                                    background-size: cover;background-position: center;">
                                                        </div>

                                                        {{-- Chart only for gender type --}}
                                                        @if($card['type'] === 'gender')
                                                            <canvas id="cardChart-{{ $loop->index }}"></canvas>
                                                        @endif
                                                        @if($card['type'] === 'single')
                                                            <canvas id="cardChart-{{ $loop->index }}"></canvas>
                                                        @endif

                                                        <img src="{{ asset($dashboardIconPath . $card['icon']) }}"
                                                            class="position-absolute top-50 start-50 translate-middle"
                                                            width="30">
                                                    </div>

                                                    <div>
                                                        <h6 class="fw-bold mb-1">@lang('localizationkeys.' . $card['title'])
                                                        </h6>

                                                        {{-- Gender cards --}}
                                                        @if($card['type'] === 'gender')
                                                            <div class="d-flex gap-1 gap-lg-2 small text-muted ">
                                                                <div class="count-font-size">
                                                                    <span class="legend-dot" style="background:#28c3b5"></span>
                                                                    @lang('localizationkeys.Men')
                                                                    ({{ \App\Helper\NumberHelper::formatByLocale($card['male']) }})
                                                                </div>
                                                                <div class="count-font-size">
                                                                    <span class="legend-dot" style="background:#f4c430"></span>
                                                                    @lang('localizationkeys.Women')
                                                                    ({{ \App\Helper\NumberHelper::formatByLocale($card['female']) }})
                                                                </div>
                                                            </div>

                                                            <h2 class="fw-bold mb-0">
                                                                {{ \App\Helper\NumberHelper::formatByLocale($card['male'] + $card['female']) }}
                                                            </h2>

                                                            {{-- Classroom card --}}
                                                        @else
                                                            <div style="font-size:9px">
                                                                <span class="legend-dot" style="background:#28c3b5"></span>
                                                                @lang('localizationkeys.Section')
                                                                ({{ \App\Helper\NumberHelper::formatByLocale($card['count']) }})
                                                            </div>
                                                            <h2 class="fw-bold mb-0">
                                                                {{ \App\Helper\NumberHelper::formatByLocale($card['count']) }}
                                                            </h2>
                                                        @endif
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </a>
                                </div>
                            @endforeach
                        </div>
                        <div class="row">
                            {{-- Financial --}}
                            <div class="col-lg-6">
                                <div class="bg-white w-full border-radius py-4 px-3">
                                    <div class="d-flex justify-content-between align-items-center mb-2">
                                        <p class="fw-bold">@lang('localizationkeys.Statement')</p>
                                        <form method="GET" action="{{ route('admin-dashboard') }}">
                                            <div class="position-relative d-inline-block">
                                                <select class="form-select month-select" name="month"
                                                    onchange="this.form.submit()">
                                                    <option value="">@lang('localizationkeys.SelectMonth')</option>

                                                    @if(isset($semesterMonths) && !empty($semesterMonths->session_name))
                                                        @php
                                                            // 1. Extract years from "2026-2027" -> $startYear = 2026, $endYear = 2027
                                                            $years = explode('-', $semesterMonths->session_name);
                                                            $startYear = trim($years[0] ?? '');
                                                            $endYear = trim($years[1] ?? $startYear);
                                                            // 2. Define academic year start & end dates (e.g., June 2026 to May 2027)
                                                            // Adjust the start month (6 = June) and end month (5 = May) to match your school system
                                                            $startDate = \Carbon\Carbon::createFromDate((int) $startYear, 6, 1)->startOfMonth();
                                                            $endDate = \Carbon\Carbon::createFromDate((int) $endYear, 5, 1)->endOfMonth();
                                                            // 3. Generate array of Carbon date instances month-by-month
                                                            $period = \Carbon\CarbonPeriod::create($startDate, '1 month', $endDate);
                                                        @endphp
                                                        @foreach($period as $date)
                                                            @php $monthVal = $date->format('m'); @endphp
                                                            <option value="{{ $monthVal }}" {{ request('month') == $monthVal ? 'selected' : '' }}>
                                                                {{ $date->format('F Y') }} {{-- Outputs: "June 2026", "July 2026",
                                                                ... --}}
                                                            </option>
                                                        @endforeach
                                                    @endif
                                                </select>
                                                <i class="fa-solid fa-chevron-down select-icon"></i>
                                            </div>
                                        </form>
                                    </div>
                                    <div class="d-flex flex-wrap gap-3 mx-1">
                                        <div class="total-income col">
                                            <a href="{{ route('schoolfeespayment.index') }}"
                                                class="text-decoration-none text-dark">
                                                <div class=" d-flex flex-column  align-items-center pt-3">
                                                    <div class="fw-bold" style="font-size: 18px;">
                                                        @lang('localizationkeys.Ks')
                                                        {{ \App\Helper\NumberHelper::formatByLocale(number_format($totalImcomes) ?? 0) }}
                                                    </div>
                                                    <p style="font-size: 14px">@lang('localizationkeys.StudentFees')</p>
                                                </div>
                                            </a>
                                        </div>
                                        <div class="total-income col">
                                            <a href="{{ route('teacherfeespayment.list') }}"
                                                class="text-decoration-none text-dark">
                                                <div
                                                    class=" d-flex flex-column justify-content-center align-items-center pt-3">
                                                    <div class="fw-bold" style="font-size: 18px;">
                                                        @lang('localizationkeys.Ks')
                                                        {{ \App\Helper\NumberHelper::formatByLocale(number_format($teacherFeePaymentCosts) ?? 0) }}
                                                    </div>
                                                    <p style="font-size: 14px">@lang('localizationkeys.TeacherSalary')</p>
                                                </div>
                                            </a>
                                        </div>
                                        {{-- <div class="total-income col">
                                            <a href="{{ route('roomassets.list') }}" class="text-decoration-none text-dark">
                                                <div
                                                    class=" d-flex flex-column justify-content-center align-items-center pt-3">
                                                    <div class="fw-bold" style="font-size: 14px;">
                                                        @lang('localizationkeys.Ks')
                                                        {{
                                                        \App\Helper\NumberHelper::formatByLocale(number_format($assetCosts)
                                                        ?? 0) }}
                                                    </div>
                                                    <p style="font-size: 14px">@lang('localizationkeys.AssetCosts')</p>
                                                </div>
                                            </a>
                                        </div> --}}
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-6 mt-md-3 mt-3 mt-lg-0">
                                <div class="bg-white w-full border-radius py-4 px-3">
                                    <!-- Add New Announcement Button -->
                                    <div class="d-flex justify-content-end mb-2">
                                        <a href="{{ route('notice.create') }}" class="btn btn-bg-color rounded text-white">
                                            @lang('localizationkeys.AddNewAnnouncement')
                                        </a>
                                    </div>
                                    <!-- Notification Box -->
                                    <div class="bg-white w-100 border py-1 px-2">
                                        <p class="text-color-red fw-bold mb-1" style="font-size: 18px;">
                                            @lang('localizationkeys.Notification')
                                        </p>

                                        @php
                                            use Illuminate\Support\Str;
                                        @endphp

                                        @if($notices)
                                            <a href="{{ route('notice.index') }}"
                                                class="text-decoration-none text-dark d-block mb-1">
                                                <p class="fw-bold mb-1">
                                                    {!! $notices->notice_title !!}
                                                </p>

                                                <p class="mb-1">
                                                    {!! Str::limit(strip_tags($notices->notice), 100, '...') !!}
                                                </p>

                                                <small class="text-success d-block">
                                                    {{ $notices->schoolClass ? $notices->schoolClass->class_name : 'All Grades' }}
                                                </small>

                                                <small class="text-muted d-block">
                                                    From: {{ \Carbon\Carbon::parse($notices->from_date)->format('d M Y H:i') }}
                                                    To: {{ \Carbon\Carbon::parse($notices->to_date)->format('d M Y H:i') }}
                                                </small>
                                            </a>
                                        @endif

                                        @if($holidays)
                                            <a href="{{ route('holidays.index') }}"
                                                class="text-decoration-none text-dark d-block mb-1">
                                                <div class="mt-1">
                                                    <p class="fw-bold mb-1">{{ $holidays->name }}</p>
                                                    <p class="mb-1">
                                                        {!! Str::limit(strip_tags($holidays->note), 100, '...') !!}
                                                    </p>
                                                    <small class="text-success d-block">All Grades</small>
                                                    <small class="text-muted d-block">
                                                        Date:
                                                        {{ \Carbon\Carbon::parse($holidays->holiday_date)->format('d M Y') }}
                                                    </small>
                                                </div>
                                            </a>
                                        @endif

                                        @if(!$notices && !$holidays)
                                            <p class="mb-1">@lang('localizationkeys.Nonotificationsavailable.')</p>
                                        @endif

                                        {{-- <p class="text-primary mt-1 mb-0">
                                            @lang('localizationkeys.Latest')
                                        </p> --}}
                                    </div>
                                </div>
                            </div>
                        </div>
                        {{-- Fee status --}}
                        <div class="container mt-3">
                            <div class="row">
                                <div class="col-md-6">
                                    <div class=" bg-white border-radius card p-4">
                                        <!-- Header -->
                                        <div class="d-flex justify-content-between align-items-center mb-3">
                                            <h6 class="fw-bold mb-0">@lang('localizationkeys.SchoolFeeStatus')</h6>
                                            <form method="GET" action="{{ route('admin-dashboard') }}">
                                                <div class="position-relative d-inline-block">
                                                    <select class="form-select month-select" name="schoolFee-month"
                                                        id="schoolFee-month" onchange="this.form.submit()">
                                                        <option value="">@lang('localizationkeys.SelectMonth')</option>

                                                        @if(isset($semesterMonths) && !empty($semesterMonths->session_name))
                                                            @php
                                                                // Extract years from "2026-2027" -> $startYear = 2026, $endYear = 2027
                                                                $years = explode('-', $semesterMonths->session_name);
                                                                $startYear = trim($years[0] ?? '');
                                                                $endYear = trim($years[1] ?? $startYear);

                                                                // Define session months (e.g., June 2026 to May 2027)
                                                                $startDate = \Carbon\Carbon::createFromDate((int) $startYear, 6, 1)->startOfMonth();
                                                                $endDate = \Carbon\Carbon::createFromDate((int) $endYear, 5, 1)->endOfMonth();

                                                                $period = \Carbon\CarbonPeriod::create($startDate, '1 month', $endDate);
                                                            @endphp

                                                            @foreach($period as $date)
                                                                @php $monthVal = $date->format('m'); @endphp
                                                                <option value="{{ $monthVal }}" {{ request('schoolFee-month') == $monthVal ? 'selected' : '' }}>
                                                                    {{ $date->format('F Y') }}
                                                                </option>
                                                            @endforeach
                                                        @endif
                                                    </select>
                                                    <i class="fa-solid fa-chevron-down select-icon"></i>
                                                </div>
                                            </form>
                                        </div>
                                        <!-- Content -->
                                        <div class="row align-items-center">
                                            <!-- Chart -->
                                            <div class="col-4">
                                                <canvas id="feeChart" width="120" height="120"></canvas>
                                            </div>
                                            <!-- Stats -->
                                            <div class="col-8">
                                                <a href="{{ route('schoolfeespayment.index', ['month' => request('schoolFee-month')]) }}"
                                                    class="text-decoration-none text-dark">
                                                    <div
                                                        class="border rounded py-3 px-2 d-flex justify-content-between align-items-center mb-2 ">
                                                        <span class="fw-bold"
                                                            style="font-size: 24">{{\App\Helper\NumberHelper::formatByLocale($paidSchoolFeesStudentsCount) }}</span>
                                                        <div class="bg-gray-100 border-radius text-center px-2">
                                                            <span class="badge bg-success-subtle text-success">
                                                                ● @lang('localizationkeys.Paid')
                                                            </span>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="{{ route('schoolfeespayment.unpaid', ['month' => request('schoolFee-month')]) }}"
                                                    class="text-decoration-none text-dark">
                                                    <div
                                                        class="border rounded py-3 px-2  d-flex justify-content-between align-items-center">
                                                        <span class="fw-bold"
                                                            style="font-size: 24">{{\App\Helper\NumberHelper::formatByLocale($unpaidSchoolFeesStudentsCount) }}</span>
                                                        <div class="bg-gray-100 border-radius text-center px-2">
                                                            <span class="badge bg-danger-subtle text-danger">
                                                                ● @lang('localizationkeys.Unpaid')
                                                            </span>
                                                        </div>
                                                    </div>
                                                </a>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                {{-- salary status --}}
                                <div class="col-md-6 mt-3 mt-md-0">
                                    <div class=" bg-white border-radius card p-4">
                                        <!-- Header -->
                                        <div class="d-flex justify-content-between align-items-center mb-3">
                                            <h6 class="fw-bold mb-0">@lang('localizationkeys.SalaryPaymentStatus')</h6>
                                            <form method="GET" action="{{ route('admin-dashboard') }}">
                                                <div class="position-relative d-inline-block">
                                                    <select class="form-select month-select" name="salary-payment-month"
                                                        onchange="this.form.submit()">
                                                        <option value="">@lang('localizationkeys.SelectMonth')</option>

                                                        @if(isset($semesterMonths) && !empty($semesterMonths->session_name))
                                                            @php
                                                                $years = explode('-', $semesterMonths->session_name);
                                                                $startYear = trim($years[0] ?? '');
                                                                $endYear = trim($years[1] ?? $startYear);
                                                                $startDate = \Carbon\Carbon::createFromDate((int) $startYear, 6, 1)->startOfMonth();
                                                                $endDate = \Carbon\Carbon::createFromDate((int) $endYear, 5, 1)->endOfMonth();

                                                                $period = \Carbon\CarbonPeriod::create($startDate, '1 month', $endDate);
                                                            @endphp

                                                            @foreach($period as $date)
                                                                @php $monthVal = $date->format('m'); @endphp
                                                                <option value="{{ $monthVal }}" {{ request('salary-payment-month') == $monthVal ? 'selected' : '' }}>
                                                                    {{ $date->format('F Y') }}
                                                                </option>
                                                            @endforeach
                                                        @endif
                                                    </select>
                                                    <i class="fa-solid fa-chevron-down select-icon"></i>
                                                </div>
                                            </form>

                                        </div>
                                        <!-- Content -->
                                        <div class="row align-items-center">
                                            <!-- Chart -->
                                            <div class="col-4">
                                                <canvas id="salaryChart" width="120" height="120"></canvas>
                                            </div>

                                            <!-- Stats -->
                                            <div class="col-8">
                                                <a href={{ route('teacherfeespayment.list', ['month' => request('salary-payment-month')]) }}
                                                    class="text-decoration-none text-dark">
                                                    <div
                                                        class="border rounded py-3 px-2 d-flex justify-content-between align-items-center mb-2 ">
                                                        <span class="fw-bold"
                                                            style="font-size: 24">{{\App\Helper\NumberHelper::formatByLocale($paidTeacherSalaryCount)}}</span>
                                                        <div class="bg-gray-100 border-radius text-center px-2">
                                                            <span class="badge bg-success-subtle text-success">
                                                                ● @lang('localizationkeys.Paid')
                                                            </span>
                                                        </div>
                                                    </div>
                                                </a>
                                                <a href="{{ route('teacherfeespayment.unpaid', ['month' => request('salary-payment-month')]) }}"
                                                    class="text-decoration-none text-dark">
                                                    <div
                                                        class="border rounded py-3 px-2  d-flex justify-content-between align-items-center">
                                                        <span class="fw-bold"
                                                            style="font-size: 24">{{\App\Helper\NumberHelper::formatByLocale($unpaidTeacherSalaryCount)}}</span>
                                                        <div class="bg-gray-100 border-radius text-center px-2">
                                                            <span class="badge bg-danger-subtle text-danger">
                                                                ● @lang('localizationkeys.Unpaid')
                                                            </span>
                                                        </div>
                                                    </div>
                                                </a>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    {{-- left side --}}
                    <div class="col-lg-3">
                        {{-- Attendance --}}
                        <div class="student-card p-4 border-0 mt-4">
                            <div class="d-flex justify-content-between align-items-center mb-4 flex-wrap gap-2">
                                <h5 class="fw-bold mb-0">@lang('localizationkeys.Attendance')</h5>
                                <form method="GET" action="{{ route('admin-dashboard') }}">
                                    <div class="date-btn-wrapper">
                                        @php
                                            $attendanceDate = request('attendance-date');
                                            try {
                                                $displayDate = $attendanceDate
                                                    ? \Carbon\Carbon::createFromFormat('d/m/Y', $attendanceDate)->format('d/m/Y')
                                                    : now()->format('d/m/Y');
                                            } catch (\Exception $e) {
                                                $displayDate = now()->format('d/m/Y');
                                            }
                                        @endphp

                                        <input type="text" id="attendance-date-picker" name="attendance-date"
                                            class="date-btn" placeholder="dd/mm/yyyy" autocomplete="off"
                                            onchange="this.form.submit()" value="{{ $displayDate }}">
                                        <i class="fa-solid fa-calendar"></i>
                                    </div>
                                </form>
                            </div>
                            @php
                                $filterDate = request('attendance-date') ?? $displayDate;
                            @endphp

                            <!-- Students -->
                            <a href="{{ route('student.list') }}" class="text-decoration-none text-dark">
                                <div
                                    class="d-flex justify-content-between align-items-center bg-green-light-100 rounded px-3 py-2 mb-3">
                                    <div>
                                        <div class="fw-semibold" style="font-size: 12px">@lang('localizationkeys.Students')
                                        </div>
                                        <div class="text-muted" style="font-size: 12px">
                                            {{ \App\Helper\NumberHelper::formatByLocale($studentCount['total']) }}
                                            @lang('localizationkeys.Total')
                                        </div>
                                    </div>
                                    <div style="width: 70px; height: 70px;">
                                        <canvas id="studentsChart"></canvas>
                                    </div>
                                </div>
                                <!-- Present -->
                                <a href="{{ route('studentAttendance.index', ['status' => 'present', 'attendance-date' => $filterDate]) }}"
                                    class="text-decoration-none text-dark">
                                    <div
                                        class="d-flex justify-content-between align-items-center bg-green-light-100 rounded px-3 py-2 mb-3">
                                        <div>
                                            <div class="fw-semibold" style="font-size: 12px">
                                                @lang('localizationkeys.Present')
                                            </div>
                                            <div class="text-muted" style="font-size: 12px">
                                                {{ \App\Helper\NumberHelper::formatByLocale($attendance['present']) }}
                                                @lang('localizationkeys.Total')
                                            </div>
                                        </div>
                                        <div style="width: 70px; height: 70px;">
                                            <canvas id="presentChart"></canvas>
                                        </div>
                                    </div>
                                </a>
                                <!-- Absent -->
                                <a href="{{ route('studentAttendance.index', ['status' => 'absent', 'attendance-date' => $filterDate]) }}"
                                    class="text-decoration-none text-dark">
                                    <div
                                        class="d-flex justify-content-between align-items-center bg-green-light-100 rounded px-3 py-2">
                                        <div>
                                            <div class="fw-semibold" style="font-size: 12px">
                                                @lang('localizationkeys.Absent')
                                            </div>
                                            <div class="text-muted" style="font-size: 12px">
                                                {{ \App\Helper\NumberHelper::formatByLocale($attendance['absent']) }}
                                                @lang('localizationkeys.Total')
                                            </div>
                                        </div>
                                        <div style="width: 70px; height: 70px;">
                                            <canvas id="absentChart"></canvas>
                                        </div>
                                    </div>
                                </a>
                        </div>
                        {{-- hostel status--}}
                        {{-- <div class="" style="border-radius: 20; background-color: white;"> --}}
                            <a href="{{ route('student.list', ['stay_hostel' => 1]) }}"
                                class="text-decoration-none text-dark">
                                <div class="p-3 w-full text-white hostel-card mt-4">
                                    <div class="fw-semibold mb-2" style="font-size: 20px">
                                        @lang('localizationkeys.StayHostelStudents')
                                    </div>
                                    <div class="d-flex justify-content-between align-items-center">
                                        <div class="fw-bold" style="font-size: 30px">
                                            {{ \App\Helper\NumberHelper::formatByLocale($studentStayHostelCount) }}
                                        </div>
                                        <div style="width:90px;height:90px;">
                                            <canvas id="hostelChart"></canvas>
                                        </div>
                                    </div>
                                </div>
                            </a>
                            {{--
                        </div> --}}
                        {{-- ferry status --}}
                        <a href="{{ route('student.list', ['take_ferry' => 1]) }}" class="text-decoration-none text-dark">
                            <div class="p-3 w-full text-white ferry-card mt-4" style="border-radius: 20px">
                                <div class="fw-semibold mb-2" style="font-size: 20px">
                                    @lang('localizationkeys.FerryStudents')
                                </div>
                                <div class="d-flex justify-content-between align-items-center">
                                    <div class="fw-bold" style="font-size: 30px">
                                        {{ \App\Helper\NumberHelper::formatByLocale($studentTakeFerryCount) }}
                                    </div>
                                    <img src="{{ asset($ferryIconPath) }}" alt="Preview Ferry Icon">
                                </div>
                            </div>
                        </a>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            // Fee Chart
            const feeCtx = document.getElementById('feeChart');
            const paidSchoolFeesStudentsCount = {{ $paidSchoolFeesStudentsCount}};
            const unpaidSchoolFeesStudentsCount = {{ $unpaidSchoolFeesStudentsCount }};
            if (feeCtx) {
                new Chart(feeCtx, {
                    type: 'doughnut',
                    data: {
                        labels: ['Paid', 'Unpaid'],
                        datasets: [{
                            data: [{{ $paidSchoolFeesStudentsCount }}, {{ $unpaidSchoolFeesStudentsCount }}],
                            backgroundColor: ['#4BD670', '#FF414B'],
                            borderWidth: 0
                        }]
                    },
                    options: {
                        cutout: '65%',
                        plugins: { legend: { display: false } }
                    }
                });
            }

            //Salary Chart 
            const salaryCtx = document.getElementById('salaryChart');
            const paidTeacherSalaryCount ={{ $paidTeacherSalaryCount }};
            const unpaidTeacherSalaryCount ={{ $unpaidTeacherSalaryCount }};
            if (salaryCtx) {
                new Chart(salaryCtx, {
                    type: 'doughnut',
                    data: {
                        labels: ['Paid', 'Unpaid'],
                        datasets: [{
                            data: [{{$paidTeacherSalaryCount}}, {{ $unpaidSchoolFeesStudentsCount }}],
                            backgroundColor: ['#4BD670', '#FF414B'],
                            borderWidth: 0
                        }]
                    },
                    options: {
                        cutout: '65%',
                        plugins: { legend: { display: false } }
                    }
                });
            }

            // Attendance Donut 
            function createDonut(id, male, female) {
                const ctx = document.getElementById(id);
                if (!ctx) return;

                new Chart(ctx, {
                    type: 'doughnut',
                    data: {
                        labels: ['Male', 'Female'],
                        datasets: [{
                            data: [male, female],
                            backgroundColor: ['#FACC15', '#14B8A6'],
                            borderWidth: 3,
                            borderColor: '#fff'
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        cutout: '75%',
                        plugins: {
                            legend: { display: false },
                            tooltip: { enabled: false }
                        }
                    },
                    plugins: [{
                        id: 'centerText',
                        afterDraw(chart) {
                            const { ctx } = chart;
                            const center = chart.getDatasetMeta(0).data[0];

                            ctx.save();
                            ctx.textAlign = 'center';
                            ctx.font = '9px sans-serif';

                            ctx.fillStyle = '#FACC15';
                            ctx.fillText(`Male-${male}`, center.x, center.y - 3);

                            ctx.fillStyle = '#14B8A6';
                            ctx.fillText(`Female-${female}`, center.x, center.y + 10);
                            ctx.restore();
                        }
                    }]
                });
            }
            // Call attendance charts HERE (same DOMContentLoaded)
            createDonut('studentsChart', {{ $studentCount['male'] }}, {{ $studentCount['female'] }});
            createDonut('presentChart', {{ $attendance['present_male'] }}, {{ $attendance['present_female'] }});
            createDonut('absentChart', {{ $attendance['absent_male'] }}, {{ $attendance['absent_female'] }});
            // Student Card Chart
            @foreach ($cards as $card)
                @if($card['type'] === 'gender')
                    new Chart(document.getElementById('cardChart-{{ $loop->index }}'), {
                        type: 'doughnut',
                        data: {
                            datasets: [{
                                data: [{{ $card['male'] }}, {{ $card['female'] }}],
                                backgroundColor: ['#14B8A6', '#FACC15'],
                                borderWidth: 2,
                                borderColor: '#fff'
                            }]
                        },
                        options: {
                            cutout: '85%',
                            plugins: { legend: { display: false }, tooltip: { enabled: false } }
                        }
                    });
                @endif

                // {{-- CLASSROOM --}}
                @if($card['type'] === 'single')
                    new Chart(document.getElementById('cardChart-{{ $loop->index }}'), {
                        type: 'doughnut',
                        data: {
                            datasets: [{
                                data: [
                                                        {{ $card['count'] }},
                                    {{ max(1, ($card['max'] ?? 100) - $card['count']) }}
                                ],
                                backgroundColor: ['#14B8A6', '#E5E7EB'],
                                borderWidth: 0
                            }]
                        },
                        options: {
                            cutout: '85%',
                            plugins: { legend: { display: false }, tooltip: { enabled: false } }
                        }
                    });
                @endif

            @endforeach
                    // Hostel Chart
                    const ctxHostel = document.getElementById('hostelChart');
            const maleStudentStayHostelCount = {{ $maleStudentStayHostelCount ?? 0 }};
            const femaleStudentStayHostelCount = {{ $femaleStudentStayHostelCount ?? 0 }};
            if (!ctxHostel) return;
            new Chart(ctxHostel, {
                type: 'doughnut',
                data: {
                    labels: ['Male', 'Female'],
                    datasets: [{
                        data: [{{ $maleStudentStayHostelCount }}, {{ $femaleStudentStayHostelCount }}],
                        backgroundColor: ['#FACC15', '#14B8A6'],
                        borderWidth: 3,
                        borderColor: '#fff'
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    cutout: '70%',
                    plugins: {
                        legend: { display: false }
                    }
                },
                plugins: [{
                    id: 'centerText',
                    afterDraw(chart) {
                        const { ctx } = chart;
                        const center = chart.getDatasetMeta(0).data[0];

                        ctx.save();
                        ctx.textAlign = 'center';
                        ctx.font = '9px sans-serif';

                        ctx.fillStyle = '#fff';
                        ctx.fillText(`Male-${maleStudentStayHostelCount}`, center.x, center.y - 3);

                        ctx.fillStyle = '#fff';
                        ctx.fillText(`Female-${femaleStudentStayHostelCount}`, center.x, center.y + 10);
                        ctx.restore();
                    }
                }]
            });
            flatpickr("#attendance-date-picker", {
                enableTime: false,
                dateFormat: "d/m/Y"
            });


        });
    </script>
@endsection