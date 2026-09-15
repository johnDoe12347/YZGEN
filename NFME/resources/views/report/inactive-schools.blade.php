@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')

            <div class="col-lg-10">
                <div class="mt-3">
                    @if (session('status'))
                        <div class="alert alert-success alert-dismissible fade show" role="alert">
                            {{ session('status') }}
                            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                        </div>
                    @endif
                    {{-- Header --}}
                    <div class="d-flex justify-content-between align-items-center">
                        <p class="fw-bold" style="font-size: 20px;">
                            @lang('localizationkeys.InactiveSchools')
                            (@lang('localizationkeys.Total')
                            {{ \App\Helpers\NumberHelper::formatByLocale($schools->total())}}
                            @lang('localizationkeys.TotalCamp'))
                        </p>
                    </div>

                    {{-- Filter --}}
                    <form action="{{ route('inactive-schools.list') }}" method="GET" class="row g-2 mb-2"
                        id="reportFilterForm">
                        <div class="col-md-2">
                            <select name="school_organization" class="form-select" style="font-size:12px"
                                id="schoolOrgFilter">
                                <option value="">@lang('localizationkeys.AllOrganizations')</option>
                                <option value="ဦးစီးဌာန" {{ request('school_organization') == 'ဦးစီးဌာန' ? 'selected' : '' }}>
                                    ဦးစီးဌာန</option>
                                <option value="တိုင်းဒေသကြီးအစိုးရ" {{ request('school_organization') == 'တိုင်းဒေသကြီးအစိုးရ' ? 'selected' : '' }}>တိုင်းဒေသကြီးအစိုးရ</option>
                                <option value="ကိုယ်ထူကိုယ်ထ" {{ request('school_organization') == 'ကိုယ်ထူကိုယ်ထ' ? 'selected' : '' }}>ကိုယ်ထူကိုယ်ထ</option>
                            </select>
                        </div>
                        <div class="col-6 ">
                            <a href="{{ route('inactivereportshools-report.print', request()->query()) }}"
                                class="btn btn-primary btn-sm normal-btn" style="width:110px" target="_blank">
                                @lang('localizationkeys.Print')
                            </a>
                            <a href="{{ route('report.reportInactiveschoolExcel', request()->all()) }}" target="_blank"
                                class="btn btn-sm btn-primary normal-btn" style="width:110px">
                                @lang('localizationkeys.ExportToExcel')
                            </a>
                        </div>
                    </form>

                    {{-- Table --}}
                    <div class="card">
                        <div class="card-body table-responsive">
                            <table class="table table-bordered">
                                <thead style="background:#dbeafe;">
                                    <tr>
                                        <th>No</th>
                                        <th>Camp Name</th>
                                        <th>Organization</th>
                                        <th>Region</th>
                                        <th>Distinct</th>
                                        <th>Township</th>
                                        <th>Inactive Date</th>
                                        <th>Reason</th>
                                    </tr>
                                </thead>

                                <tbody>
                                    @forelse($schools as $index => $school)
                                        <tr>
                                            <td>
                                                {{ $schools->firstItem() + $index }}
                                            </td>
                                            <td>{{ $school->school_name }}</td>
                                            <td>{{ $school->school_organization }}</td>
                                            <td>{{ $school->regionState->region_state_name ?? '-' }}</td>
                                            <td>{{ $school->distinct->distinct_name ?? '-' }}</td>
                                            <td>{{ $school->township->township_name ?? '-' }}</td>
                                            <td>
                                                {{ $school->inactive_date ? \Carbon\Carbon::parse($school->inactive_date)->format('d-m-Y') : '-' }}
                                            </td>
                                            <td>{{ $school->reason ?? '-' }}</td>
                                        </tr>
                                    @empty
                                        <tr>
                                            <td colspan="8" class="text-center">
                                                No Inactive Schools Found
                                            </td>
                                        </tr>
                                    @endforelse
                                </tbody>
                            </table>
                        </div>

                        {{-- Pagination --}}
                        <div class="d-flex justify-content-between p-3">
                            {{-- <p>Total: {{ $schools->total() }}</p> --}}
                            {{ $schools->links() }}
                        </div>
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