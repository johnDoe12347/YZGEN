@extends('layouts.app')
<style>
    .input-icon {
        position: absolute;
        right: 10px;
        top: 50%;
        transform: translateY(-50%);
        padding: 0px;
        margin: 0px;
        pointer-events: none;
    }
</style>
@section('content')
    <div class="container-fluid">
        <div class="row">
            {{-- Left Menu --}}
            @include('layouts.left-menu')
            {{-- Main Content --}}

            <div class="col mt-3">
                @if (session('status'))
                    <div class="alert alert-success alert-dismissible fade show" role="alert">
                        {{ session('status') }}
                        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                    </div>
                @endif
                <div class="d-flex justify-content-between align-items-center">
                    <p class="fw-bold" style="font-size: 20px;">
                        @lang('localizationkeys.CampReport')
                        (@lang('localizationkeys.Total')
                        {{ \App\Helpers\NumberHelper::formatByLocale($schools->total())}}
                        @lang('localizationkeys.TotalCamp'))
                    </p>
                </div>
                <div class="row align-items-center">
                    {{-- Filter Form --}}
                    <form action="{{ route('camp-report.list') }}" method="GET" id="reportFilterForm">
                        <div class="row g-2 align-items-center ">
                            <div class="col-12 col-md-2">
                                <select class="form-select " name="school_organization" style="font-size:12px"
                                    id="schoolOrgFilter">
                                    <option value="">@lang('localizationkeys.AllOrganizations')</option>
                                    <option value="ဦးစီးဌာန" {{ request('school_organization') == 'ဦးစီးဌာန' ? 'selected' : '' }}>
                                        ဦးစီးဌာန</option>
                                    <option value="တိုင်းဒေသကြီးအစိုးရ" {{ request('school_organization') == 'တိုင်းဒေသကြီးအစိုးရ' ? 'selected' : '' }}>
                                        တိုင်းဒေသကြီးအစိုးရ</option>
                                    <option value="ကိုယ်ထူကိုယ်ထ" {{ request('school_organization') == 'ကိုယ်ထူကိုယ်ထ' ? 'selected' : '' }}>ကိုယ်ထူကိုယ်ထ</option>
                                </select>
                            </div>
                            <div class="col-6 col-md-2 position-relative">
                                <input type="text" name="from_date" value="{{ request('from_date') }}"
                                    class="my-form-control datepicker pe-5" placeholder="Select From Date">
                                <img src="/public/Calendar.svg" alt="Calendar img" class="input-icon">
                            </div>

                            <div class="col-6 col-md-2 position-relative">
                                <input type="text" name="to_date" value="{{ request('to_date') }}"
                                    class="my-form-control datepicker pe-5" placeholder="Select To Date">
                                <img src="/public/Calendar.svg" alt="Calendar img" class="input-icon">
                            </div>
                            {{-- <div class="col-12 col-md-3">
                                <select class="form-select" name="region" style="font-size:12px" id="regionFilter"
                                    onchange="this.form.submit()">
                                    <option value="">@lang('localizationkeys.AllRegionStates')</option>
                                    @foreach($regions as $region)
                                    <option value="{{ $region->id }}" {{ request('region')==$region->id ? 'selected' : ''
                                        }}>
                                        {{ $region->region_state_name }}
                                    </option>
                                    @endforeach
                                </select>
                            </div> --}}
                            <div class="col-12 col-md-6">
                                <button class="btn btn-primary btn-sm normal-btn" style="width:110px">
                                    @lang('localizationkeys.Search')
                                </button>
                                <a href="{{ route('camp-report.print', request()->query()) }}"
                                    class="btn btn-primary btn-sm normal-btn" target="_blank" style="width:110px">
                                    @lang('localizationkeys.Print')
                                </a>
                                <a href="{{ route('report.reportCampexportExcelFile', request()->all()) }}" target="_blank"
                                    class="btn btn-sm btn-primary normal-btn" style="width:110px">
                                    @lang('localizationkeys.ExportToExcel')
                                </a>
                            </div>
                        </div>
                    </form>
                </div>
                <div class="card">
                    <div class="card-body table-responsive">
                        @if(!request('from_date') || !request('to_date'))
                            <div class="alert alert-info">
                                Please select <b>From Date</b> and <b>To Date</b> first.
                            </div>
                        @else
                            <table class="table table-bordered">
                                <thead style="font-size:14px; background-color: #dbeafe;">
                                    <tr style="text-align: center">
                                        <th>@lang('localizationkeys.No')</th>
                                        <th>@lang('localizationkeys.CampName')</th>
                                        <th>@lang('localizationkeys.DepartmentAndOrganization')</th>
                                        <th>@lang('localizationkeys.RegionStates')</th>
                                        <th>@lang('localizationkeys.Distinct')</th>
                                        <th>@lang('localizationkeys.Township')</th>
                                        {{-- <th>@lang('localizationkeys.Actions')</th> --}}
                                    </tr>
                                </thead>

                                <tbody style="font-size:12px;background:transparent">
                                    @forelse($schools as $index => $school)
                                        <tr>
                                            <td style="text-align: right">
                                                {{ \App\Helpers\NumberHelper::formatByLocale($schools->firstItem() + $index) }}
                                            </td>
                                            <td style="text-align: left">{{ $school->school_name }}</td>
                                            <td style="text-align: left">{{ $school->school_organization }}</td>
                                            <td style="text-align: left">{{ $school->regionState->region_state_name ?? '-' }}
                                            </td>
                                            <td style="text-align: left">{{ $school->distinct->distinct_name ?? '-' }}</td>
                                            <td style="text-align: left">{{ $school->township->township_name ?? '-' }}</td>
                                        </tr>
                                    @empty
                                        <tr>
                                            <td colspan="8" class="text-center">
                                                @lang('localizationkeys.NoDataFound')
                                            </td>
                                        </tr>
                                    @endforelse
                                </tbody>
                            </table>
                        @endif
                        {{-- Pagination --}}
                    </div>
                    <div
                        class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center ">
                        {{-- <p class="fw-bold"> @lang('localizationkeys.Total'):
                            {{ \App\Helpers\NumberHelper::formatByLocale($schools->total())}}
                            @lang('localizationkeys.TotalCamp')
                        </p> --}}
                        {{ $schools->appends(request()->query())->links() }}
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const orgFilter = document.getElementById('schoolOrgFilter');
            const form = document.getElementById('reportFilterForm');
            orgFilter.addEventListener('change', function () {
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
            onChange: function (selectedDates) {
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
            let fromDate = new Date(parts[2], parts[1] - 1, parts[0]);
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