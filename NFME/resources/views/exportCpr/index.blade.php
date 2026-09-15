@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')

            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <p class="fw-bold fs-4 mt-2">@lang('localizationkeys.ReportCardDetails')</p>

                {{-- Daily CPR --}}
                <div class="bg-white-10 mb-4">
                    <div class="card-header fw-bold">@lang('localizationkeys.Daily5CRecords')</div>
                    <div class="card-body">
                        <form method="GET" action="{{ route('export-cpr.index', $student->id) }}" class="row mb-3">
                        <input type="hidden" name="student_id" value="{{ $student_id }}">

                        <div class="col-md-3">
                            <input type="date" name="daily_from_date" value="{{ $daily_from_date }}" class="form-control" placeholder="From Date">
                        </div>
                        <div class="col-md-3">
                            <input type="date" name="daily_to_date" value="{{ $daily_to_date }}" class="form-control" placeholder="To Date">
                        </div>
                        <div class="col-md-6 d-flex align-items-start">
                            <button type="submit" class="btn btn-primary me-2">@lang('localizationkeys.Search')</button>
                            <a href="{{ route('export-cpr.print.daily', ['id' => $student->id, 'from_date' => $daily_from_date, 'to_date' => $daily_to_date]) }}" 
                            class="btn btn-outline-dark" target="_blank">
                                <i class="fas fa-print me-1"></i> @lang('localizationkeys.Print')
                            </a>
                        </div>
                    </form>
                        <div style="max-height: 500px; overflow-y: auto;">
                            <div class="row">
                                <div class="col-md-3">
                                <p style="text-decoration: underline">@lang('localizationkeys.Name') :{{$student->first_name?? '-'}}</p>
                                </div>
                                <div class="col-md-3">
                                <p style="text-decoration: underline">@lang('localizationkeys.Grade') :{{$school_classes->schoolClass->class_name?? '-'}}</p>
                                </div>
                                </div>
                        <table class="table table-bordered">
                            <thead>
                                <tr>
                                    <th>#</th>
                                    <th>@lang('localizationkeys.Date')</th>
                                    @foreach ($assessment_criteria as $type)
                                        <th>{!! \Mews\Purifier\Facades\Purifier::clean( $type->criteria_name) !!}</th>
                                    @endforeach
                                </tr>
                            </thead>
                            <tbody>
                                @foreach ($daily_cprs as $index=> $row)
                                    <tr>
                                        <td>{{$index+1}}</td>
                                        <td>{{ $row['date'] }}</td>
                                        @foreach ($assessment_criteria as $type)
                                            <td>{{ $row[$type->criteria_name] }}</td>
                                        @endforeach
                                    </tr>
                                @endforeach
                            </tbody>
                        </table>
                    </div>
                    </div>

                    {{-- Monthly CPR --}}
                    <div class="bg-white-10 my-4">
                        <div class="card-header fw-bold">@lang('localizationkeys.Monthly5CsRecords')</div>
                        <div class="card-body">
                            <form method="GET" action="{{ route('export-cpr.index', $student->id) }}" class="row mb-3">
                                <input type="hidden" name="section" value="monthly">
                                <div class="col-md-3">
                                    <select name="month" id="month" class="form-select" onchange="this.form.submit()">
                                        <option value="" selected>@lang('localizationkeys.AllMonths')</option>
                                        <option value="06" {{ request('month') == '06' ? 'selected' : '' }}>June</option>
                                        <option value="07" {{ request('month') == '07' ? 'selected' : '' }}>July</option>
                                        <option value="08" {{ request('month') == '08' ? 'selected' : '' }}>August</option>
                                        <option value="09" {{ request('month') == '09' ? 'selected' : '' }}>September</option>
                                        <option value="10" {{ request('month') == '10' ? 'selected' : '' }}>October</option>
                                        <option value="11" {{ request('month') == '11' ? 'selected' : '' }}>November</option>
                                        <option value="12" {{ request('month') == '12' ? 'selected' : '' }}>December</option>
                                        <option value="01" {{ request('month') == '01' ? 'selected' : '' }}>Junuary</option>
                                        <option value="02" {{ request('month') == '02' ? 'selected' : '' }}>Febuary</option>
                                        <option value="03" {{ request('month') == '03' ? 'selected' : '' }}>March</option>
                                        <option value="04" {{ request('month') == '04' ? 'selected' : '' }}>April</option>
                                        <option value="05" {{ request('month') == '05' ? 'selected' : '' }}>May</option>
                                    </select>
                                </div>
                                <div class="col">
                                <a href="{{ route('export-cpr.print.monthly', ['id' => $student->id]) }}" 
                            class="btn btn-outline-dark" target="_blank">
                                <i class="fas fa-print me-1"></i> @lang('localizationkeys.Print')
                            </a>
                            </div>
                            </form>
                            <div style="max-height: 500px; overflow-y: auto;">
                                <div class="row">
                                <div class="col-md-3">
                                <p style="text-decoration: underline">@lang('localizationkeys.Name') :{{$student->first_name?? '-'}}</p>
                                </div>
                                <div class="col-md-3">
                                <p style="text-decoration: underline">@lang('localizationkeys.Class') :{{$school_classes->schoolClass->class_name?? '-'}}</p>
                                </div>
                                </div>
                                <table class="table table-bordered">
                                <thead>
                                    <tr>
                                        <th>@lang('localizationkeys.Description')</th>
                                        @foreach ($months as $month)
                                            <th>{{ $month }}</th>
                                        @endforeach
                                        <th>@lang('localizationkeys.AverageGrade')</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @foreach ($monthlyGrade as $row)
                                        <tr>
                                            <td>{!! \Mews\Purifier\Facades\Purifier::clean($row['criteria']) !!}</td>
                                            @foreach ($months as $month)
                                                <td>{{ $row['grades'][$month] }}</td>
                                            @endforeach
                                            <td>{{$row['average_grade']}}</td>
                                        </tr>
                                    @endforeach
                                </tbody>
                            </table>
                            </div>
                        </div>
                    </div>

                    {{-- Quarterly CPR --}}
                    <div class=" mb-4">
                        <div class="card-header fw-bold">@lang('localizationkeys.QuarterlyCprRecords')</div>
                        <div class="card-body">
                            <form method="GET" action="{{ route('export-cpr.index', $student->id) }}" class="row mb-3">
                                <input type="hidden" name="section" value="quarly">
                                <div class="col-md-3">
                                    <select name="chapter_end_type_id" class="form-select" onchange="this.form.submit()">
                                        <option value="">@lang('localizationkeys.AllTypes')</option>
                                        @foreach($chapter_end_types as $type)
                                            <option value="{{ $type->id }}" {{ $chapter_end_type_id == $type->id ? 'selected' : '' }}>
                                                {{ $type->chapter_end_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>
                                <div class="col">
                                <a href="{{ route('export-cpr.print.quarterly', ['id' => $student->id]) }}" 
                            class="btn btn-outline-dark" target="_blank">
                                <i class="fas fa-print me-1"></i> @lang('localizationkeys.Print')
                            </a>
                            </div>
                            </form>
                            <div style="max-height: 500px; overflow-y: auto; margin-top: 10px;">
                                <div class="row">
                                <div class="col-md-3">
                                <p style="text-decoration: underline">@lang('localizationkeys.Name') :{{$student->first_name?? '-'}}</p>
                                </div>
                                <div class="col-md-3">
                                <p style="text-decoration: underline">@lang('localizationkeys.Class') :{{$school_classes->schoolClass->class_name?? '-'}}</p>
                                </div>
                                </div>
                                <table class="table table-bordered">
                                    <thead>
                                        <tr>
                                            <th>@lang('localizationkeys.Subjects')</th>
                                            @foreach ($chapter_end_types as $item)
                                                <th>{{$item->chapter_end_name}}</th>
                                            @endforeach
                                            <th>@lang('localizationkeys.AverageGrade')</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                    @foreach ($quarly_cprs as $courseId => $records)
                                        @php
                                            $course = $records->first()->course; 
                                            $overallGrade = $records->first()->overall_grade_average ?? '-';
                                        @endphp
                                        <tr>
                                            <td>{{ $course->course_name }}</td>

                                            @foreach ($chapter_end_types as $type)
                                                @php
                                                    $record = $records->firstWhere('chapter_end_type_id', $type->id);
                                                @endphp
                                                <td>{{ $record->grade ?? '-' }}</td>
                                                @endforeach
                                                <td>{{ $overallGrade }}</td>
                                        </tr>
                                    @endforeach
                                    <tr>
                                             <td class="fw-bold"  style="vertical-align: top; padding: 10px;">
                                                ကျောင်းခေါ်ကြိမ်(%ဖြင့် ဖော်ပြရန်)
                                            </td>

                                            @foreach ($chapter_end_types as $type)
                                                 <td>{{ $attendancePercentages[$type->id] ?? 0 }}%</td>
                                            @endforeach
                                        </tr>
                                        <tr>
                                        </tr>
                                        <tr>
                                            <td class="fw-bold" rowspan="2" style="vertical-align: top; padding: 10px;">
                                                အတန်းပိုင်ဆရာမ၏လက်မှတ်<br>အမည်
                                            </td>

                                            @foreach ($chapter_end_types as $type)
                                                <td rowspan="2">________________</td>
                                            @endforeach
                                        </tr>
                                        <tr>
                                        </tr>
                                        <tr>
                                             <td class="fw-bold" rowspan="2" style="vertical-align: top; padding: 10px;">
                                                ကျောင်းအုပ်ကြီး၏လက်မှတ်<br>အမည်
                                            </td>

                                            @foreach ($chapter_end_types as $type)
                                                <td rowspan="2">________________</td>
                                            @endforeach
                                        </tr>
                                        <tr></tr>
                                        <tr>
                                             <td class="fw-bold" rowspan="2" style="vertical-align: top; padding: 10px;">
                                                အုပ်ထိန်းသူ၏လက်မှတ်<br>အမည်
                                            </td>

                                            @foreach ($chapter_end_types as $type)
                                                <td rowspan="2">________________</td>
                                            @endforeach
                                        </tr> </tr>                            
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
@endsection