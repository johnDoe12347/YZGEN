@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-3">
                    <div class="col ps-4">
                        <!-- <h1 class="display-6 mb-3"><i class="ms-auto bi bi-grid"></i> {{ __('Dashboard') }}</h1> -->
                        <div class="row dashboard gap-1">
                            <div class="flex justify-between items-center">
                                    <div>
                                    <p class="fs-5 fw-bolder">စာရင်းချုပ်</p>
                                    <p>ကျောင်းပြင်ပနှင့် တစ်သက်တာပညာရေးဦးစီးဌာန</p>
                                    </div>
                                    <div></div>
                                </div>
                            <div class="col-12 col-md-6 col-lg-3 my-2">
                                <div class="d-flex  justify-content-between p-3"
                                    style="background-color: #4DC152; border-radius: 14px;">
                                    <!-- Left Icon Box -->
                                        <img src="/dashboardImg/studentIcon.svg"  />
                                    <!-- Text -->
                                    <div class="ms-2">
                                        <p class="m-0 fw-bold" style="font-size: 14px; color: #fff;">
                                            စုစုပေါင်းကျောင်းသား
                                        </p>
                                        <p class="m-0" style="font-size: 20px; color: #fff;">
                                            678
                                        </p>
                                    </div>
                                    <!-- Action menu icon -->
                                    <div class="ms-auto">
                                        <img src="/dashboardImg/ActionIcon.svg" style="width: 22px; cursor: pointer;" />
                                    </div>
                                </div>
                            </div>
                        <div class="col-12 col-md-6 col-lg-3 my-2">
                            <div class="d-flex p-3 " 
                                style="background-color: #cddeff; border-radius: 14px;">
                                <!-- Left Icon -->
                                <img src="/dashboardImg/organiztionIcon.svg" />
                                <!-- Text -->
                                <div class="ms-2">
                                    <p class="m-0 fw-bold" style="font-size: 14px;">ဦးစီးဌာန</p>
                                    <p class="m-0" style="font-size: 20px;">678</p>
                                </div>
                                <!-- Action menu icon -->
                                <div class="ms-auto">
                                    <img src="/dashboardImg/ActionIcon.svg" style="width: 22px; cursor: pointer;" />
                                </div>
                            </div>
                        </div>
                        
                        <div class="col-12 col-md-6 col-lg-3 my-2">
                            <div class="d-flex p-3 " 
                                style="background-color: #ffd365; border-radius: 14px;">
                                <!-- Left Icon -->
                                <img src="/dashboardImg/organiztionIcon.svg" />
                                <!-- Text -->
                                <div class="ms-2">
                                    <p class="m-0 fw-bold" style="font-size: 14px;">တိုင်းဒေသကြီးအစိုးရ</p>
                                    <p class="m-0" style="font-size: 20px;">678</p>
                                </div>
                                <!-- Action menu icon -->
                                <div class="ms-auto">
                                    <img src="/dashboardImg/ActionIcon.svg" style="width: 22px; cursor: pointer;" />
                                </div>
                            </div>
                        </div>

                        <div class="col-12 col-md-3 my-2">
                            <div class="d-flex p-3 " 
                                style="background-color: #c3ebfa; border-radius: 14px;">
                                <!-- Left Icon -->
                                <img src="/dashboardImg/organiztionIcon.svg" />
                                <!-- Text -->
                                <div class="ms-2">
                                    <p class="m-0 fw-bold" style="font-size: 14px;">ကိုယ်ထူကိုယ်ထ</p>
                                    <p class="m-0" style="font-size: 20px;">678</p>
                                </div>
                                <!-- Action menu icon -->
                                <div class="ms-auto">
                                    <img src="/dashboardImg/ActionIcon.svg" style="width: 22px; cursor: pointer;" />
                                </div>
                            </div>
                        </div>
                        </div>
                        @if($studentCount > 0)
                            <div class="mt-3 d-flex flex-column flex-md-row align-items-start align-items-md-center">
                                <div class="col-12 col-md-3">
                                    <span class="ps-2 me-2">Students %</span>
                                    <span class="badge rounded-pill border" style="background-color: #0678c8;"> @lang('localizationkeys.Male')</span>
                                    <span class="badge rounded-pill border" style="background-color: #49a4fe;"> @lang('localizationkeys.Female')</span>
                                </div>
                                @php
                                    $maleStudentPercentage = round(($maleStudentsBySession / $studentCount), 2) * 100;
                                    $maleStudentPercentageStyle = "style='background-color: #0678c8; width: $maleStudentPercentage%'";

                                    $femaleStudentPercentage = round((($studentCount - $maleStudentsBySession) / $studentCount), 2) * 100;
                                    $femaleStudentPercentageStyle = "style='background-color: #49a4fe; width: $femaleStudentPercentage%'";
                                @endphp
                                <div class="col-12 col-md-9 my-2 my-md-0 progress">
                                    <div class="progress-bar progress-bar-striped" role="progressbar"
                                        {!!$maleStudentPercentageStyle!!} aria-valuenow="{{$maleStudentPercentage}}"
                                        aria-valuemin="0" aria-valuemax="100">{{$maleStudentPercentage}}%</div>
                                    <div class="progress-bar progress-bar-striped" role="progressbar"
                                        {!!$femaleStudentPercentageStyle!!} aria-valuenow="{{$femaleStudentPercentage}}"
                                        aria-valuemin="0" aria-valuemax="100">{{$femaleStudentPercentage}}%</div>
                                </div>
                            </div>
                        @endif

                         @if(Auth::user()->teacher_level == "ကျောင်းအုပ်ကြီး" || Auth::user()->role == 'Admin')                    
                        <div class="row align-items-md-stretch mt-4">
                            <div class="col-md-4">
                                <div class="p-3 border rounded-3 text-white" style="height: 100%;background-color: #28a745" >
                                    <h5 class="mb-3 border-bottom pb-2">@lang('localizationkeys.SalaryStatus') </h5>
                                    <form method="GET" action="{{ route('dashboard') }}">
                                        <div class="col-md-5 mb-3">
                                            <select id="month" name="month" style="font-size: 12px" class="form-select"
                                                onchange="this.form.submit()">
                                                <option value="">Select Month</option>
                                                <option value="01" {{ request('month') == '01' ? 'selected' : '' }}>January
                                                </option>
                                                <option value="02" {{ request('month') == '02' ? 'selected' : '' }}>February
                                                </option>
                                                <option value="03" {{ request('month') == '03' ? 'selected' : '' }}>March
                                                </option>
                                                <option value="04" {{ request('month') == '04' ? 'selected' : '' }}>April
                                                </option>
                                                <option value="05" {{ request('month') == '05' ? 'selected' : '' }}>May
                                                </option>
                                                <option value="06" {{ request('month') == '06' ? 'selected' : '' }}>June
                                                </option>
                                                <option value="07" {{ request('month') == '07' ? 'selected' : '' }}>July
                                                </option>
                                                <option value="08" {{ request('month') == '08' ? 'selected' : '' }}>August
                                                </option>
                                                <option value="09" {{ request('month') == '09' ? 'selected' : '' }}>September
                                                </option>
                                                <option value="10" {{ request('month') == '10' ? 'selected' : '' }}>October
                                                </option>
                                                <option value="11" {{ request('month') == '11' ? 'selected' : '' }}>November
                                                </option>
                                                <option value="12" {{ request('month') == '12' ? 'selected' : '' }}>December
                                                </option>
                                            </select>
                                        </div>
                                    </form>

                                    <div class="d-flex justify-content-between align-items-center mb-2">
                                        <div class="d-flex align-items-center gap-2">
                                            @if (Auth::check() && Auth::user()->role == 'Admin')
                                                <a href="{{ route('teacherfeespayment.list', ['month' => request('month')]) }}"
                                                    style="color: white; text-decoration: none;">
                                                    <i class="bi bi-check-circle-fill text-success"></i>
                                                    <span class="fw-semibold">@lang('localizationkeys.PaidStaff')</span>
                                                </a>
                                            @else
                                                <i class="bi bi-check-circle-fill text-white"></i>
                                                <span class="fw-semibold">@lang('localizationkeys.PaidStaff')</span>
                                            @endif
                                        </div>
                                        <span class="fs-5 fw-bold ">{{ $paidTeacherSalaryCount }}</span>
                                    </div>

                                    <div class="d-flex justify-content-between align-items-center">
                                        @if (Auth::check() && Auth::user()->role == 'Admin')
                                            <a href="{{ route('teacherfeespayment.unpaid', ['month' => request('month')]) }}"
                                                style="color: white; text-decoration: none;">
                                                <div class="d-flex align-items-center gap-2">
                                                    <i class="bi bi-x-circle-fill text-danger"></i>
                                                    <span class="fw-semibold">@lang('localizationkeys.UnpaidStaff')</span>
                                                </div>
                                            </a>
                                        @else
                                            <div class="d-flex align-items-center gap-2">
                                                <i class="bi bi-x-circle-fill text-danger"></i>
                                                <span class="fw-semibold">@lang('localizationkeys.UnpaidStaff')</span>
                                            </div>
                                        @endif
                                        <span class="fs-5 fw-bold ">{{ $unpaidTeacherSalaryCount }}</span>
                                    </div>
                                    <div class="d-flex justify-content-between align-items-center mt-3 ">
                                        <span class="text-black" style="font-size: 13px;">@lang('localizationkeys.TotalAmount')</span>
                                        <span class="text-black fw-bold" style="font-size: 13px;">
                                            {{ number_format($totalPaidSalaryAmount) }}MMK
                                        </span>
                                    </div>
                                </div>
                            </div>

                            {{-- School Fee status --}}
                            <div class="col-md-4 my-2 my-md-0   ">
                                <div class="p-3 bg-dark text-white rounded-3 shadow-sm" style="height: 100%;">
                                    <h5 class="mb-3 border-bottom pb-2">@lang('localizationkeys.SchoolFees')</h5>
                                    <form method="GET" action="{{ route('dashboard') }}">
                                        <div class="col-md-5 mb-3">
                                            <select name="monthforSchoolFees" style="font-size: 12px" class="form-select"
                                                onchange="this.form.submit()">
                                                <option value="">Select Month</option>
                                                <option value="01" {{ request('monthforSchoolFees') == '01' ? 'selected' : '' }}>January</option>
                                                <option value="02" {{ request('monthforSchoolFees') == '02' ? 'selected' : '' }}>February</option>
                                                <option value="03" {{ request('monthforSchoolFees') == '03' ? 'selected' : '' }}>March</option>
                                                <option value="04" {{ request('monthforSchoolFees') == '04' ? 'selected' : '' }}>April</option>
                                                <option value="05" {{ request('monthforSchoolFees') == '05' ? 'selected' : '' }}>May</option>
                                                <option value="06" {{ request('monthforSchoolFees') == '06' ? 'selected' : '' }}>June</option>
                                                <option value="07" {{ request('monthforSchoolFees') == '07' ? 'selected' : '' }}>July</option>
                                                <option value="08" {{ request('monthforSchoolFees') == '08' ? 'selected' : '' }}>August</option>
                                                <option value="09" {{ request('monthforSchoolFees') == '09' ? 'selected' : '' }}>September</option>
                                                <option value="10" {{ request('monthforSchoolFees') == '10' ? 'selected' : '' }}>October</option>
                                                <option value="11" {{ request('monthforSchoolFees') == '11' ? 'selected' : '' }}>November</option>
                                                <option value="12" {{ request('monthforSchoolFees') == '12' ? 'selected' : '' }}>December</option>
                                            </select>
                                        </div>
                                    </form>

                                    <div class="d-flex justify-content-between align-items-center mb-2">
                                        <div class="d-flex align-items-center gap-2">
                                            @if (Auth::check() && Auth::user()->role == 'Admin')
                                                <a href="{{ route('schoolfeespayment.index', ['month' => request('monthforSchoolFees')]) }}"
                                                    style="color: white; text-decoration: none;">
                                                    <i class="bi bi-check-circle-fill text-success"></i>
                                                    <span class="fw-semibold">@lang('localizationkeys.PaidStudents')</span>
                                                </a>
                                            @else
                                                <i class="bi bi-check-circle-fill text-success"></i>
                                                <span class="fw-semibold">@lang('localizationkeys.PaidStudents')</span>
                                            @endif
                                        </div>
                                        <span class="fs-5 fw-bold text-white">{{ $paidSchoolFeesStudentsCount }}</span>
                                    </div>

                                    <div class="d-flex justify-content-between align-items-center">
                                        @if (Auth::check() && Auth::user()->role == 'Admin')
                                            <a href="{{ route('schoolfeespayment.unpaid', ['month' => request('monthforSchoolFees')]) }}"
                                                style="color: white; text-decoration: none;">
                                                <div class="d-flex align-items-center gap-2">
                                                    <i class="bi bi-x-circle-fill text-danger"></i>
                                                    <span class="fw-semibold">@lang('localizationkeys.UnpaidStudents')</span>
                                                </div>
                                            </a>
                                        @else
                                            <div class="d-flex align-items-center gap-2">
                                                <i class="bi bi-x-circle-fill text-danger"></i>
                                                <span class="fw-semibold">@lang('localizationkeys.UnpaidStudents')</span>
                                            </div>
                                        @endif
                                        <span class="fs-5 fw-bold text-white">{{ $unpaidSchoolFeesStudentsCount }}</span>
                                    </div>
                                    <div class="d-flex justify-content-between align-items-center mt-3">
                                        <span class="text-white" style="font-size: 13px;">Total Amount</span>
                                        <span class="text-white fw-bold" style="font-size: 13px;">
                                            {{ number_format($totalPaidAmount) }}@lang('localizationkeys.Money')
                                        </span>
                                    </div>

                                </div>
                            </div>

                            {{-- Asset cost --}}
                            <div class="col-md-4">
                                <div class="p-3 bg-white-10 border rounded-3 " style="height: 250px; background-color: #dfb038;">
                                    <h5 class="mb-2 border-bottom pb-2 text-white" >@lang('localizationkeys.RoomAssetCost')</h5>

                                    {{-- Filter by Class --}}
                                    <form method="GET" action="{{ route('dashboard') }}">
                                        <div class="col-md-5 mb-2 ">
                                            <select id="asset_class_id" name="asset_class_id" class="form-select"
                                                onchange="this.form.submit()" style="font-size: 12px">
                                                <option value="">All Grades</option>
                                                @foreach($school_classes as $class)
                                                    <option value="{{ $class->id }}" class="text-black" style="font-size: 14px" {{ request('asset_class_id') == $class->id ? 'selected' : '' }}>
                                                        {{ $class->class_name }}
                                                    </option>
                                                @endforeach
                                                <option value="other" {{ request('asset_class_id') == 'administrator' ? 'selected' : '' }}>
                                                    @lang('localizationkeys.Administrator')</option>
                                            </select>
                                        </div>
                                    </form>

                                    {{-- Scrollable Card List --}}
                                    <div style="max-height: 100px; overflow-y: auto;" class="d-flex flex-column gap-1">
                                        @forelse($assetCostsByGrade as $row)
                                            <div class="d-flex justify-content-between align-items-center p-1 rounded shadow-sm "
                                                style="cursor: pointer;"
                                                onclick="window.location.href='{{ route('roomassets.list', ['class_id' => $row->class_id, 'id' => $row->id]) }}'">
                                                <div class="d-flex align-items-center gap-1">
                                                    <div>
                                                        <div class="fw-bold text-white" style="font-size: 14px">{{ $row->class_name }}
                                                        </div>
                                                        <small class="text-muted" style="font-size: 12px">@lang('localizationkeys.TapToView')</small>
                                                    </div>
                                                </div>

                                                <div class="text-end">
                                                    <span class="badge bg-primary " style="font-size: 12px;paddding:2px;">
                                                        {{ number_format($row->total_cost, 0) }}
                                                    </span>
                                                </div>
                                            </div>
                                        @empty
                                            <p class="text-muted text-center">@lang('localizationkeys.NoDataFound')</p>
                                        @endforelse
                                    </div>

                                    {{-- Grand Total --}}
                                    @php
                                        $totalCost = $assetCostsByGrade->sum('total_cost');
                                    @endphp
                                    <div class="text-end fw-bold mt-2 border-top pt-2 text-white">
                                        Total: <span class="text-white">{{ number_format($totalCost, 0) }} </span>
                                    </div>
                                </div>
                            </div>

                        </div>
                        @endif

                    </div>

                    <div class="row mt-4">
                        <div class="col-lg-6 ">
                            <div class="card mb-3" style="font-size: 16px">
                                @if(Auth::user()->role == "Admin")
                                        <div class="card-header bg-transparent fw-bold"><i class="bi bi-calendar-event me-2"></i>
                                            @lang('localizationkeys.TimeTable')</div>
                                        <div class="card-body text-dark">

                                            <form method="GET" action="{{ route('dashboard') }}" class="row mb-4">
                                                <div class="col-md-4">
                                                    <label for="class_id" class="form-label" style="font-size: 14px">@lang('localizationkeys.FilterByClass')</label>
                                                    <select name="class_id" id="class_id" class="form-select"
                                                        style="font-size: 14px" onchange="this.form.submit()">
                                                        <option value="">@lang('localizationkeys.AllClasses')</option>
                                                        @foreach ($classes as $class)
                                                            <option value="{{ $class->id }}" {{ $class_id == $class->id ? 'selected' : '' }}>
                                                                {{ $class->class_name }}
                                                            </option>
                                                        @endforeach
                                                    </select>
                                                </div>

                                                <div class="col-md-4" hidden>
                                                    <label for="teacher_id" class="form-label" style="font-size: 14px">@lang('localizationkeys.FilterByTeacher')</label>
                                                    <select name="teacher_id" id="teacher_id" class="form-select"
                                                        style="font-size: 14px">
                                                        <option value="">@lang('localizationkeys.AllTeachers')</option>
                                                        @foreach ($teachers as $teacher)
                                                            <option value="{{ $teacher->id }}" {{ $teacher_id == $teacher->id ? 'selected' : '' }}>
                                                                {{ $teacher->first_name }}
                                                            </option>
                                                        @endforeach
                                                    </select>
                                                </div>
                                            </form>

                                            @include('session-messages')
                                            @include('components.timetable.timetable-calendar', ['routines' => $routines])

                                            {{-- <div class="overflow-auto" style="height: 250px;">
                                                <div class="list-group">
                                                    <a href="#" class="list-group-item list-group-item-action">
                                                        <div class="d-flex w-100 justify-content-between">
                                                            <h5 class="mb-1">List group item heading</h5>
                                                            <small>3 days ago</small>
                                                        </div>
                                                        <p class="mb-1">Some placeholder content in a paragraph.</p>
                                                        <small>And some small print.</small>
                                                    </a>
                                                </div>
                                            </div> --}}
                                        </div>
                                    </div>
                                @else
                                    <div class="card-header bg-transparent fw-bold"><i class="bi bi-calendar-event me-2"></i> @lang('localizationkeys.Event')
                                    </div>
                                    <div class="card-body text-dark">
                                        @include('components.events.event-calendar', ['editable' => 'false', 'selectable' => 'false'])
                                    </div>
                                </div>
                            @endif
                    </div>

                    {{-- Student role Noice --}}

                    <div class="col-lg-6">
                        <div class="card mb-3">
                            <div class="bg-light p-3 rounded shadow-sm">
                                <div class="d-flex justify-content-between align-items-center mb-3">
                                    <h5 class="fw-bold mb-0">@lang('localizationkeys.NoticeBoard')</h5>
                                </div>
                                <div style="max-height: 400px; overflow-y: auto;">
                                    @forelse($notices as $notice)
                                        <div class="d-flex align-items-start bg-white p-3 mb-3 rounded border"
                                            style="box-shadow: 0 1px 3px rgba(0,0,0,0.05);">
                                            <div class="flex-grow-1">
                                                <div class="" style="max-height: 250px; overflow-y: auto;">
                                                    {!! \Mews\Purifier\Facades\Purifier::clean($notice->notice) !!}
                                                </div>
                                                <div class="text-muted small mb-1">
                                                    <i class="bi bi-calendar2"></i>
                                                    @if($notice->from_date)
                                                        {{ \Carbon\Carbon::parse($notice->from_date)->format('d M Y') }}
                                                    @endif
                                                    @if($notice->to_date)
                                                        - {{ \Carbon\Carbon::parse($notice->to_date)->format('d M Y') }}
                                                    @endif
                                                </div>
                                                @if($notice->schoolClass)
                                                    <div class="text-muted small">
                                                        {{ $notice->schoolClass->class_name }}
                                                        @if($notice->notice_type === 'online')
                                                            ・Online
                                                        @else
                                                            ・On Campus
                                                        @endif
                                                    </div>
                                                @endif
                                            </div>
                                        </div>
                                    @empty
                                        <div class="text-muted small">@lang('localizationkeys.NoDataFound')</div>
                                    @endforelse
                                </div>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
        @include('layouts.footer')
    </div>
    </div>
    </div>
@endsection