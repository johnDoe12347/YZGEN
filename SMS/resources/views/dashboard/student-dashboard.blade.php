@extends('layouts.app')
@php
    $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
    $isEnableServer = env('IS_ENABLE_SERVER', false);
    if ($isEnableServer) {
        $studentDashboardImgPath = $imagePathPrefix . '/studentDashboardImg/studentImg.svg';
        $studentDefaultProfileImgPath = $imagePathPrefix . '/studentDashboardImg/studentProfile.png';
        $studentBirthdayCakeImgPath = $imagePathPrefix . '/studentDashboardImg/birthday-cake.png';
        $teacherDashboardLunchImgPath = $imagePathPrefix . '/teacherDashboardImg/lunch.svg';
    } else {
        $studentDashboardImgPath = '/studentDashboardImg/studentImg.svg';
        $studentDefaultProfileImgPath = '/studentDashboardImg/studentProfile.png';
        $studentBirthdayCakeImgPath = '/studentDashboardImg/birthday-cake.png';
        $teacherDashboardLunchImgPath = '/teacherDashboardImg/lunch.svg';
    }
@endphp
@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10 bg-white-10">
                <div class="row">
                    <div class="d-flex justify-content-between align-items-center my-3">
                        <p class="fw-semibold" style="font-size: 24px">@lang('localizationkeys.StudentDashboard')</p>
                    </div>
                    {{-- left side --}}
                    <div class="col-lg-9">
                        <div class="school-banner-wrapper position-relative">
                            <div class="school-banner text-white">
                                <div class="row align-items-center">
                                    <!-- LEFT CONTENT -->
                                    <div class="col-md-8">
                                        <h4 class="fw-bold mb-3">YZGen Private High School</h4>
                                        <div class="d-flex flex-wrap gap-4 small">
                                            <div>
                                                <div class="text-white-50">{{$studentName}}</div>
                                                <div class="fw-semibold">{{$promotion_info->id_card_number}}</div>
                                            </div>
                                            <div>
                                                <div class="text-white-50">@lang('localizationkeys.Grade')</div>
                                                <div class="fw-semibold">{{$promotion_info->schoolClass->class_name}}</div>
                                            </div>
                                            <div>
                                                <div class="text-white-50">@lang('localizationkeys.JoinedDate')</div>
                                                <div class="fw-semibold">{{ $joinedDate }}</div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <!-- image -->
                            <img src="{{ asset($studentDashboardImgPath) }}"
                                class="subject-teacher-school-banner-image d-none d-md-block" alt="Students">
                        </div>
                         <!-- Notices and Holidays -->
                        <div class="row g-3 mt-4">
                            @php use Illuminate\Support\Str; @endphp

                            @foreach ($notices as $notice)
                                <div class="col-md-4">
                                    <a href="{{ route('notice.index') }}" class="text-decoration-none text-dark h-100 d-block">
                                        <div class="notice-card h-100">
                                            <h5 class="notice-title">
                                                {{ $notice->notice_title }}
                                            </h5>

                                            <p class="notice-text fw-bold" style="line-height: 1.5rem">
                                                {!! Str::limit(strip_tags($notice->notice), 100, '...') !!}
                                            </p>

                                            <small class="text-success">
                                                {{ $notice->schoolClass ? $notice->schoolClass->class_name : 'All Grades' }}
                                            </small>

                                            <span class="notice-time text-muted d-block mt-2">
                                                From: {{ \Carbon\Carbon::parse($notice->from_date)->format('d M Y H:i') }}
                                                To: {{ \Carbon\Carbon::parse($notice->to_date)->format('d M Y H:i') }}
                                            </span>
                                        </div>
                                    </a>
                                </div>
                            @endforeach

                            @if($holidays)
                                <div class="col-md-4">
                                    <a href="{{ route('holidays.index') }}" class="text-decoration-none text-dark h-100 d-block">
                                        <div class="notice-card h-100">
                                            <h5 class="notice-title">
                                                {{ $holidays->name }}
                                            </h5>

                                            <p class="notice-text fw-bold" style="line-height: 1.5rem">
                                                {!! Str::limit(strip_tags($holidays->note), 100, '...') !!}
                                            </p>

                                            <small class="text-success">All Grades</small>

                                            <span class="notice-time text-muted d-block mt-2">
                                                Date: {{ \Carbon\Carbon::parse($holidays->holiday_date)->format('d M Y') }}
                                            </span>
                                        </div>
                                    </a>
                                </div>
                            @endif

                            @if($notices->isEmpty() && !$holidays)
                                <div class="col-12">
                                    <div class="alert alert-info text-center">
                                        No notices or holidays found
                                    </div>
                                </div>
                            @endif
                        </div>
                    </div>
                    {{-- right side --}}
                    <div class="col-lg-3 col-12 mt-4 mt-lg-0 ">
                        <div class="student-card text-center shadow-md border-0 w-full" style=" border-radius: 16px;">
                            <div class="card-body p-4">
                                <!-- Avatar -->
                                <div class="mb-3">
                                    <img src="{{ asset($student->photo ?? $studentDefaultProfileImgPath) }}"
                                        class="img-fluid rounded-circle mb-2" style="max-width: 100px;max-height:100px"
                                        alt="Profile photo">
                                </div>
                                <!-- Name -->
                                <h5 class="fw-semibold mb-1">{{$studentName}}</h5>
                                <!-- Grade -->
                                <p class="text-muted mb-3">{{$promotion_info->schoolClass->class_name}}</p>
                                <!-- Birthday Box -->
                                <div class="border rounded-3 p-3 d-flex align-items-center gap-3 text-start my-4">
                                    <div class="d-flex align-items-center justify-content-center rounded-3"
                                        style="width: 40px; height: 40px; background-color:#eef0ff">
                                        <img src="{{ asset($studentBirthdayCakeImgPath) }}" />
                                    </div>
                                    <div>
                                        <div class="fw-medium">@lang('localizationkeys.Birthday')</div>
                                        <small class="text-muted d-block">
                                            {{ \Carbon\Carbon::parse($student->birthday)->format('d F Y') }}
                                        </small>
                                        <small class="text-muted d-block">
                                            ({{ \Carbon\Carbon::parse($student->birthday)->age }}) years old
                                        </small>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                {{-- Timetable --}}
                <div class="row mt-3 table-responsive">
                    <table class=" text-center timetable-table" style="overflow: auto">
                        <thead>
                            <tr>
                                <th>
                                    <div class="table-column-box text-white" style="background-color: #06C270">
                                        @lang('localizationkeys.DateAndTime')
                                    </div>
                                </th>
                                @foreach($times as $time)
                                    <th>
                                        <div class="table-column-box text-white"
                                            style="font-size: 13px; background-color: #06C270;">{{ $time }}</div>
                                    </th>
                                @endforeach
                            </tr>
                        </thead>
                        <tbody>
                            @foreach($timetable as $day => $slots)
                                <tr>
                                    <td>
                                        <div
                                            class="table-column-box align-middle text-center bg-warning fw-bold bg-success text-white">
                                            {{ ucfirst($day) }}
                                        </div>
                                    </td>
                                    @foreach($slots as $time => $slot)
                                        {{-- Break Time --}}
                                        @if($time === '11:00 AM-12:00 PM')
                                            @if($loop->parent->first)
                                                <td class="bg-light text-center align-middle" rowspan="{{ count($timetable) }}">
                                                    <img src="{{ asset($teacherDashboardLunchImgPath) }}" alt="Lunch Break">
                                                </td>
                                            @endif
                                        @elseif($slot === null)
                                            <td></td>
                                            {{-- Normal Class --}}
                                        @else
                                            <td>
                                                <div class="subject-box d-flex justify-content-center align-items-center flex-column">
                                                    <strong>{{ $slot->course->course_name }}</strong>
                                                    <div class="teacher px-2 py-1"
                                                        style="background-color: #154AB8; border-radius: 10px;width:fit-content;">
                                                        Tr- {{ $slot->teacher->first_name ?? 'N/A' }}
                                                    </div>
                                                </div>
                                            </td>
                                        @endif
                                    @endforeach
                                </tr>
                            @endforeach
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    </div>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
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
            createDonut('studentsChart', 151, 201);
            createDonut('presentChart', 150, 198);
            createDonut('absentChart', 1, 3);
        })
    </script>
@endsection