@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')

            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <h3 class="my-3">@lang('localizationkeys.Monthly5CRecordsList')</h3>

                <!-- Filter Form -->
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form method="GET" action="{{ route('monthly-cpr.index') }}" class="row mb-4 align-items-end">
                        <div class="col-6 col-md-3">
                            <label for="class_id" class="form-label">@lang('localizationkeys.SelectClass')</label>
                            <select name="class_id" id="class_id" class="form-select" onchange="this.form.submit()">
                                <option value="">@lang('localizationkeys.AllClasses')</option>
                                @foreach($school_classes as $class)
                                    <option value="{{ $class->id }}" {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                        {{ $class->class_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>

                        <div class="col-6 col-md-3">
                            <label for="month" class="form-label">@lang('localizationkeys.SelectMonth')</label>
                            <select name="month" id="month" class="form-select" onchange="this.form.submit()">
                                <option value="">@lang('localizationkeys.AllMonths')</option>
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

                        <div class="col-12 col-md-3 mt-1 mt-md-0">
                            <label for="search" class="form-label">@lang('localizationkeys.SearchStudentByName')</label>
                            <input type="text" id="search" name="search" class="form-control"
                                value="{{ request('search') }}" placeholder="Student name">
                        </div>

                        <div class="col-12 col-md-3 mt-2 mt-md-0 mb-md-0">
                            <a href="#" class="btn btn-outline-primary" style="width: fit-content" id="monthly-cpr-btn">
                                <i class="fa-solid fa-plus"></i> @lang('localizationkeys.AddMonthly5C')
                            </a>
                        </div>
                    </form>

                    <!-- CPR Records -->
                    @if(count($cprs))
                        <div class="table-responsive">
                            @php
                                $groupedCprs = $cprs->getCollection()->groupBy('student_id');
                                $Sindex = 0;
                            @endphp

                            @foreach($groupedCprs as $studentId => $studentCprs)
                                @php
                                    $Sindex += 1;
                                    $student = $studentCprs->first()->student;
                                @endphp

                                <div class="mb-2">
                                    <div class="bg-light d-flex flex-wrap justify-content-between align-items-center px-3 py-2">
                                        <h5 class="mb-0 fs-6 fs-md-5">
                                            {{$Sindex}})
                                            {{ $student->promotion->id_card_number ?? '-' }}/{{ $student->first_name }}
                                        </h5>
                                    </div>
                                    <div class="table-responsive">
                                        <table class="table table-bordered table-hover align-middle bg-white-10">
                                            <thead class="table-secondary">
                                                <tr>
                                                    <th>#</th>
                                                    <th>@lang('localizationkeys.5CsType')</th>
                                                    <th>@lang('localizationkeys.Grade')</th>
                                                    <th>@lang('localizationkeys.Note')</th>
                                                    <th>@lang('localizationkeys.AssessmentMonth')</th>
                                                    <th>@lang('localizationkeys.Actions')</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                @foreach($studentCprs as $i => $cpr)
                                                    <tr>
                                                        <td>{{ $i + 1 }}</td>
                                                        <td>{!! \Mews\Purifier\Facades\Purifier::clean($cpr->criteria->criteria_name ?? '-') !!}
                                                        </td>
                                                        <td>{{ $cpr->grade }}</td>
                                                        <td>{{ $cpr->notes ?? '-' }}</td>
                                                        <td>{{ \Carbon\Carbon::parse($cpr->assessment_month)->format('M Y') }}</td>
                                                        <td>
                                                            <a href="{{ route('monthly-cpr.edit', $cpr->id) }}"
                                                                class="btn btn-sm btn-outline-primary">@lang('localizationkeys.Edit')</a>
                                                            <form action="{{ route('monthly-cpr.destroy', $cpr->id) }}" method="POST"
                                                                style="display:inline-block;"
                                                                onsubmit="return confirm('Are you sure you want to delete this CPR?');">
                                                                @csrf
                                                                @method('DELETE')
                                                                <button type="submit"
                                                                    class="btn btn-sm btn-outline-danger">@lang('localizationkeys.Delete')</button>
                                                            </form>
                                                        </td>
                                                    </tr>
                                                @endforeach
                                            </tbody>
                                        </table>
                                    </div>
                                </div>
                            @endforeach
                        </div>
                        <div class="mt-3">
                            {{ $cprs->appends(request()->query())->links() }}
                        </div>
                    @else
                        <div class="alert alert-warning mt-4">@lang('localizationkeys.NoDataFound')</div>
                    @endif
                </div>
            </div>
        </div>
    </div>

    <script>
        let searchTimeout;
        document.getElementById('search').addEventListener('keyup', function () {
            clearTimeout(searchTimeout);
            searchTimeout = setTimeout(() => {
                this.form.submit();
            }, 500);
        });
        window.onload = function () {
            const searchInput = document.getElementById('search');
            if (searchInput) {
                searchInput.focus();
                const val = searchInput.value;
                searchInput.value = '';
                searchInput.value = val;
            }
        };
        document.addEventListener("DOMContentLoaded", function () {
            const btn = document.getElementById("monthly-cpr-btn");
            if (window.innerWidth < 768) {
                // Mobile
                btn.href = "{{ route('monthly-cpr.mobile') }}";
            } else {
                // Desktop
                btn.href = "{{ route('monthly-cpr.create') }}";
            }

            // Also update on resize (optional)
            window.addEventListener("resize", function () {
                if (window.innerWidth < 768) {
                    btn.href = "{{ route('monthly-cpr.mobile') }}";
                } else {
                    btn.href = "{{ route('monthly-cpr.create') }}";
                }
            });
        });
    </script>
@endsection