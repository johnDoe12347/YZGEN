@extends('layouts.app')

@section('content')
    <style>
        .grade-selector .btn-check:checked+.btn {
            background-color: #0d6efd !important;
            color: #fff !important;
        }

        html,
        body {
            overflow-x: hidden;
        }

        /* Ensure table wrapper never exceeds page width */
        .table-responsive {
            overflow-x: auto;
            -webkit-overflow-scrolling: touch;
        }
    </style>
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col-lg-10 mt-3">
                <p class="fw-bold fs-4 mb-2">@lang('localizationkeys.Daily5Cs')</p>
                <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">
                    {{-- Class & Date Filter --}}
                    <form method="GET" action="{{ route('daily-cpr.create') }}" class="row mb-3">
                        <div class="col-md-3">
                            <label for="class_id" class="form-label mb-1">@lang('localizationkeys.SelectClass')</label>
                            <select name="class_id" id="class_id" class="form-select" onchange="this.form.submit()">
                                <option value="">@lang('localizationkeys.SelectClass')</option>
                                @foreach($school_classes as $school_class)
                                    <option value="{{ $school_class->id }}" {{ request('class_id') == $school_class->id ? 'selected' : '' }}>
                                        {{ $school_class->class_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>
                        <div class="col-md-3">
                            <label for="recorded_date" class="form-label mb-1">@lang('localizationkeys.SelectDate')</label>
                            <input type="text" name="recorded_date" id="recorded_date" class="form-control"
                                value="{{ request('recorded_date', \Carbon\Carbon::now()->format('d/m/Y')) }}"
                                onchange="this.form.submit()">
                        </div>
                        <div class="col d-flex align-items-end justify-content-end">
                            <button type="button" class="btn btn-outline-primary me-2"
                                onclick="document.getElementById('dailyCprForm')?.requestSubmit()">
                                @lang('localizationkeys.Save')
                            </button>
                            <a href="{{ route('daily-cpr.index') }}"
                                class="btn btn-outline-primary">@lang('localizationkeys.Daily5CList')</a>
                        </div>
                    </form>

                    {{-- No Class Selected Message --}}
                    @if(empty(request('class_id')))
                        <div class="alert alert-info text-center mt-4">
                            @lang('localizationkeys.SelectClassInDropdown')
                        </div>
                    @else
                        {{-- CPR Entry Table or No Students Found --}}

                        <form id="dailyCprForm" action="{{ route('daily-cpr.store') }}" method="POST">
                            @csrf
                            <input type="hidden" name="class_id" value="{{ request('class_id') }}">
                            <input type="hidden" name="recorded_date"
                                value="{{ request('recorded_date', now()->toDateString()) }}">

                            {{-- Desktop Table --}}
                            <div class="table-responsive border bg-white d-none d-md-block">
                                <table class="table table-hover">
                                    <thead
                                        style="position: sticky; top: 0; background-color:rgb(216, 228, 232); vertical-align:middle">
                                        <tr>
                                            <th>#</th>
                                            <th>@lang('localizationkeys.Students')</th>
                                            @foreach($assessment_criteria as $type)
                                                <th>{!! \Mews\Purifier\Facades\Purifier::clean($type->criteria_name) !!}</th>
                                            @endforeach
                                        </tr>
                                    </thead>
                                    <tbody>
                                        @if(isset($students) && count($students) > 0)
                                            @foreach($students as $index => $student)
                                                <tr>
                                                    <td>{{ $students->firstItem() + $index }}</td>
                                                    <td>{{ $student->student->first_name }}</td>

                                                    @foreach($assessment_criteria as $type)
                                                        @php
                                                            $grade = $students_with_cprs[$student->student->id][$type->id][0]->grade ?? 'B';
                                                            $note = $students_with_cprs[$student->student->id][$type->id][0]->notes ?? '';
                                                        @endphp
                                                        <td>
                                                            <div class="grade-selector">
                                                                @foreach(['A', 'B', 'C', 'D'] as $g)
                                                                    <input type="radio" class="btn-check"
                                                                        name="student_cpr[{{ $student->student->id }}][{{ $type->id }}]"
                                                                        id="grade-{{ $student->student->id }}-{{ $type->id }}-{{ $g }}"
                                                                        value="{{ $g }}" autocomplete="off" {{ $grade == $g ? 'checked' : '' }}>
                                                                    <label class="btn border"
                                                                        for="grade-{{ $student->student->id }}-{{ $type->id }}-{{ $g }}">
                                                                        {{ $g }}
                                                                    </label>
                                                                @endforeach
                                                            </div>
                                                        </td>
                                                    @endforeach
                                                </tr>
                                            @endforeach
                                        @else
                                            {{-- No Students Found Message Inside Table --}}
                                            <tr>
                                                <td colspan="{{ 2 + count($assessment_criteria) }}" class="text-center py-4">
                                                    <div class=" mb-0">
                                                        No students found in the selected class.
                                                    </div>
                                                </td>
                                            </tr>
                                        @endif
                                    </tbody>
                                </table>
                                {{ $students->appends(request()->query())->links() }}
                            </div>

                            <div class="mt-3">
                                <button type="submit" class="btn btn-outline-primary">
                                    @lang('localizationkeys.Save')
                                </button>
                            </div>
                        </form>
                    @endif
                </div>
            </div>
        </div>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const form = document.getElementById('dailyCprForm');

            if (!form) return;

            form.addEventListener('submit', function (e) {
                e.preventDefault();

                if (!confirm('Are you sure to save daily CPR records?')) return;

                const formData = new FormData(form);

                fetch(form.action, {
                    method: 'POST',
                    headers: {
                        'Accept': 'application/json',
                        'X-CSRF-TOKEN': '{{ csrf_token() }}'
                    },
                    body: formData
                })
                    .then(async response => {
                        const data = await response.json();

                        if (!response.ok) throw data;

                        return data;
                    })
                    .then(data => {
                        alert(data.message || 'Daily CPR saved successfully!');
                        window.location.href = "{{ route('daily-cpr.index') }}";
                    })
                    .catch(error => {
                        let message = 'Something went wrong.';

                        if (error?.error) {
                            message = error.error;
                        } else if (error?.errors) {
                            message = Object.values(error.errors).flat().join('\n');
                        }

                        alert(message);
                    });
            });
        });

        $(function () {
            flatpickr("#recorded_date", {
                enableTime: false,
                dateFormat: "d/m/Y",
            });
        });
    </script>
@endsection