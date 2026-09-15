@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-0 pt-lg-3">
                    <div class="col">
                        @if (session('success'))
                            <div class="alert alert-success alert-dismissible fade show" role="alert">
                                {{ session('success') }}
                                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                            </div>
                        @endif
                            <div class="d-flex justify-content-between align-items-center">
                                <p class="fw-bold" style="font-size: 20px;">@lang('localizationkeys.InactiveStudents') (@lang('localizationkeys.Total')
                                                {{ \App\Helpers\NumberHelper::formatByLocale($students->total())}}
                                                @lang('localizationkeys.StudentTotal'))</p>
                            </div>
                            <div class="row align-items-center mb-2">
                            <!-- FILTER AREA (UNCHANGED LOGIC) -->
                                <form action="{{ route('inactivestudentreport.list') }}" method="GET" id="reportFilterForm">
                                    <div class="row g-2 align-items-center mb-2">
                                        {{-- Organization --}}
                                        <div class="col-12 col-md-2">
                                            <select class="form-select my-form-control"
                                                name="school_organization"
                                                id="schoolOrgFilter"
                                                style="font-size:12px">
                                                <option value="">@lang('localizationkeys.AllOrganizations')</option>
                                                <option value="ဦးစီးဌာန"
                                                    {{ request('school_organization') == 'ဦးစီးဌာန' ? 'selected' : '' }}>
                                                    ဦးစီးဌာန
                                                </option>
                                                <option value="တိုင်းဒေသကြီးအစိုးရ"
                                                    {{ request('school_organization') == 'တိုင်းဒေသကြီးအစိုးရ' ? 'selected' : '' }}>
                                                    တိုင်းဒေသကြီးအစိုးရ
                                                </option>
                                                <option value="ကိုယ်ထူကိုယ်ထ"
                                                    {{ request('school_organization') == 'ကိုယ်ထူကိုယ်ထ' ? 'selected' : '' }}>
                                                    ကိုယ်ထူကိုယ်ထ
                                                </option>
                                            </select>
                                        </div>
                                        <div class="col-12 col-md-6 ">
                                            <a href="{{ route('inactivereportstudents-report.print', request()->query()) }}"
                                            class="btn btn-primary btn-sm normal-btn"
                                            target="_blank">
                                                @lang('localizationkeys.Print')
                                            </a>
                                            <a href="{{ route('report.reportInactivestudentExcel', request()->all()) }}" target="_blank"
                                            class="btn btn-sm btn-primary normal-btn">
                                            @lang('localizationkeys.ExportExcel')
                                            </a>
                                        </div>
                                        
                                        {{-- <div class="col-6 col-md-3">
                                            <input type="text" name="from_date" value="{{ request('from_date') }}"
                                                class="my-form-control datepicker" placeholder="Select From Date">
                                        </div>
                                        <div class="col-6 col-md-3">
                                            <input type="text" name="to_date" value="{{ request('to_date') }}"
                                                class="my-form-control datepicker" placeholder="Select To Date">
                                        </div> --}}
                                        {{-- <div class="col-6 col-md-3">
                                            <button class="btn btn-primary btn-sm">
                                                @lang('localizationkeys.Search')
                                            </button>
                                            <a href="{{ route('inactivereportstudents-report.print', request()->query()) }}"
                                            class="btn btn-primary btn-sm"
                                            target="_blank">
                                                @lang('localizationkeys.Print')
                                            </a>
                                        </div> --}}
                                    </div>
                                </form>
                            {{-- </div> --}}
                        </div>
                        @include(
                            'session-messages',
                            ['errors' => $errors],
                            ['success' => session('success')]
                        )
                        <div class="card">
                            <div class="card-body table-responsive">
                                {{-- @if(!request('from_date') || !request('to_date'))
                                <div class="alert alert-info">
                                    Please select <b>From Date</b> and <b>To Date</b> first.
                                </div>
                                @else --}}
                                <table class="table table-bordered">
                                <thead style="font-size:14px; background-color:#dbeafe;">
                                <tr>
                                    <th>@lang('localizationkeys.No')</th>
                                            <th>@lang('localizationkeys.Name')</th>
                                            <th>@lang('localizationkeys.Level')</th>
                                            <th>@lang('localizationkeys.Gender')</th>
                                            <th>@lang('localizationkeys.DateofBirth')</th>
                                            <th>@lang('localizationkeys.Age')</th>
                                            <th>@lang('localizationkeys.FatherName')</th>
                                            <th>@lang('localizationkeys.MotherName')</th>
                                            <th>@lang('localizationkeys.CampName')</th>
                                            <th>@lang('localizationkeys.Township')</th>
                                            <th>@lang('localizationkeys.Organization')</th>
                                            <th>@lang('localizationkeys.LastAttendedSchoolName')</th>
                                            <th>@lang('localizationkeys.LastAttendedSchoolTownship')</th>
                                            <th>@lang('localizationkeys.LastAttendedSchoolGrade')</th>
                                            <th>@lang('localizationkeys.LastAttendedSchoolYear')</th>
                                            <th>@lang('localizationkeys.CreatedAt')</th>
                                            <th>@lang('localizationkeys.Reason')</th>
                                            </tr>
                                            </thead>
                                            <tbody style="font-size:12px">
                                            @forelse($students as $index => $report)
                                            <tr>
                                                <td style="text-align: right">
                                                    {{ \App\Helpers\NumberHelper::formatByLocale($students->firstItem() + $index) }}
                                                </td>
                                                <td style="text-align: left"><a href="{{ route('student.profile', $report->id) }}" style="outline:none; text-decoration: none; color: black;">{{ $report->student_name }}</a>
                                                </td>
                                                <td style="text-align: left">{{ $report->level }}</td>
                                                <td style="text-align: left">{{ $report->gender }}</td>
                                                <td style="text-align: right">
                                                    {{ \App\Helpers\NumberHelper::formatByLocale($report->dob->format('d-m-Y')) }}
                                                </td>
                                                <td style="text-align: right">
                                                    @php
                                                        $dob = $report->dob;
                                                        $today = now();
                                                        $years = $today->year - $dob->year;
                                                        $months = $today->month - $dob->month;
                                                        if ($months < 0) {
                                                            $years--;
                                                            $months += 12;
                                                        }
                                                        $yearPart = \App\Helpers\NumberHelper::formatByLocale($years) ;
                                                        $monthPart = \App\Helpers\NumberHelper::formatByLocale($months) ;
                                                    @endphp
                                                    {{ $yearPart }} @lang('localizationkeys.Year') {{ $monthPart }} @lang('localizationkeys.Month')
                                                </td>
                                                <td style="text-align: left">
                                                    {{ $report->parentInfo->father_name ?? 'N/A' }}
                                                </td>
                                                <td style="text-align: left">
                                                    {{ $report->parentInfo->mother_name ?? 'N/A' }}
                                                </td>
                                                <td style="text-align: left">
                                                    {{ $report->schoolInfo->school_name ?? 'N/A' }}
                                                </td>
                                                <td style="text-align: left">
                                                    {{ $report->township->township_name ?? 'N/A' }}
                                                </td>
                                                <td style="text-align: left">
                                                    {{ $report->schoolInfo->school_organization ?? 'N/A' }}
                                                </td>
                                                <td style="text-align: left">{{ $report->last_attended_school_name }}</td>
                                                <td style="text-align: left">{{ $report->last_attended_school_township }}</td>
                                                <td style="text-align: left">{{ $report->last_attended_school_grade }}</td>
                                                <td style="text-align: left">{{ $report->last_attended_school_year }}</td>
                                                <td>{{ $report->created_at->format('d-m-Y H:i:s') }}</td>
                                                <td>{{ $report->reason }}</td>
                                                </tr>
                                                @empty
                                                <tr>
                                                <td colspan="19" class="text-center">
                                                No Report Data
                                                </td>
                                                </tr>
                                                </tr>
                                                @endforelse
                                                </tbody>
                                                </table>
                                                {{-- @endif --}}
                                                {{-- Pagination --}}
                                        </div>
                                        <div class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center ">
                                            {{-- <p class="fw-bold"> 
                                            </p> --}}
                                            {{-- {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($reports->links())}} --}}
                                            {{ $students->links() }}
                                        </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>      
        <script>
            document.addEventListener('DOMContentLoaded', function() {
            const orgFilter = document.getElementById('schoolOrgFilter');
            const form = document.getElementById('reportFilterForm');
            orgFilter.addEventListener('change', function(){
            form.submit();
            });
            });
            flatpickr(".datepicker", {
                dateFormat: "d-m-Y"
            });
            const toPicker = flatpickr("input[name='to_date']", {
                dateFormat: "d-m-Y"
            });
            const fromPicker = flatpickr("input[name='from_date']", {
                dateFormat: "d-m-Y",
                onChange: function(selectedDates) {
                    if (selectedDates.length > 0) {
                        let fromDate = selectedDates[0];
                        // restrict earlier dates
                        toPicker.set('minDate', fromDate);
                        // get end of month
                        let endOfMonth = new Date(
                            fromDate.getFullYear(),
                            fromDate.getMonth() + 1,
                            0
                        );
                        // auto bind end of month
                        toPicker.setDate(endOfMonth);
                    }
                }
            });
            // handle page reload (Laravel request values)
            const existingFrom = document.querySelector("input[name='from_date']").value;
            if (existingFrom) {
                let parts = existingFrom.split("-");
                let fromDate = new Date(parts[2], parts[1]-1, parts[0]);
                toPicker.set('minDate', fromDate);
                // if to_date is empty → auto fill end of month
                if (!document.querySelector("input[name='to_date']").value) {
                    let endOfMonth = new Date(
                        fromDate.getFullYear(),
                        fromDate.getMonth() + 1,
                        0
                    );
                    toPicker.setDate(endOfMonth);
                }
            }
        </script>
@endsection
