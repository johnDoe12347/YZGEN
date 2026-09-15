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

            <p class="fw-bold fs-4 mt-1 mb-0">@lang('localizationkeys.Daily5C')</p>
            <div class="col-lg-10 mt-3 bg-white-10">
                <div class="d-flex justify-content-between align-items-center flex-wrap my-3 border-t border-bottom">

                    {{-- Class & Date Filter --}}
                    <form method="GET" action="{{ route('daily-cpr.mobile') }}">
                        <div class="row mb-3">
                            <!-- Class select -->
                            <div class="col-6">
                                <label for="class_id"
                                    class="form-label mx-2 mb-1 fs-6">@lang('localizationkeys.Class')</label>
                                <select name="class_id" id="class_id" class="form-select mx-2"
                                    onchange="this.form.submit()">
                                    <option value="">@lang('localizationkeys.SelectClass')</option>
                                    @foreach($school_classes as $school_class)
                                        <option value="{{ $school_class->id }}" {{ request('class_id') == $school_class->id ? 'selected' : '' }}>
                                            {{ $school_class->class_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>

                            <!-- Date select -->
                            <div class="col-6">
                                <label for="recorded_date"
                                    class="form-label mx-2 mb-1 fs-6">@lang('localizationkeys.Date')</label>
                                <input type="date" name="recorded_date" id="recorded_date" class="form-control mx-2"
                                    value="{{ request('recorded_date', now()->toDateString()) }}"
                                    onchange="this.form.submit()">
                            </div>
                        </div>

                        <!-- Student select full width -->
                        <div class="row">
                            <div class="col-12">
                                <label for="student_id"
                                    class="form-label mb-1 fs-6">@lang('localizationkeys.StudentName')</label>
                                <select name="student_id" id="student_id" class="form-select" onchange="this.form.submit()">
                                    <option value="">@lang('localizationkeys.AllStudents')</option>
                                    @foreach($students_dropdown as $student)
                                        <option value="{{ $student->student->id }}" {{ request('student_id') == $student->student->id ? 'selected' : '' }}>
                                            {{$student->id_card_number}}/{{ $student->student->first_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>
                        </div>
                    </form>
                </div>

                {{-- Daily CPR Table --}}
                @if(isset($students) && count($students) > 0)
                    <form action="{{ route('daily-cpr.store') }}" method="POST">
                        @csrf
                        <input type="hidden" name="class_id" value="{{ request('class_id') }}">
                        <input type="hidden" name="recorded_date" value="{{ request('recorded_date', now()->toDateString()) }}">

                        {{-- Desktop Table --}}
                        {{-- Mobile Cards --}}
                        <div class="d-block d-md-none" style="font-size: 14px">
                            @foreach($studentByStudentId as $student)
                                <div class="card mb-3">
                                    <div class="card-header fw-bold">
                                        {{$student->id_card_number}}/{{$student->student->first_name}}
                                    </div>
                                    <div class="card-body">
                                        @foreach($assessment_criteria as $type)
                                            @php
                                                $grade = $students_with_cprs[$student->student->id][$type->id][0]->grade ?? '';
                                            @endphp
                                            <div class="row">
                                                <div class="col-5">
                                                    <p class="mb-1 text-start">
                                                        {!! \Mews\Purifier\Facades\Purifier::clean($type->criteria_name) !!}
                                                    </p>
                                                </div>
                                                <div class="grade-selector col-7">
                                                    @foreach(['A', 'B', 'C', 'D'] as $g)
                                                        <input type="radio" class="btn-check"
                                                            name="student_cpr[{{ $student->student->id }}][{{ $type->id }}]"
                                                            id="mobile-grade-{{ $student->student->id }}-{{ $type->id }}-{{ $g }}"
                                                            value="{{ $g }}" autocomplete="off" {{ $grade == $g ? 'checked' : '' }}>
                                                        <label class="btn border"
                                                            for="mobile-grade-{{ $student->student->id }}-{{ $type->id }}-{{ $g }}">
                                                            {{ $g }}
                                                        </label>
                                                    @endforeach
                                                </div>
                                            </div>
                                        @endforeach

                                        @php
                                            $general_note = '';
                                            foreach ($assessment_criteria as $type) {
                                                $general_note = $students_with_cprs[$student->student->id][$type->id][0]->notes ?? '';
                                                break;
                                            }
                                        @endphp
                                        {{-- <input type="text" class="form-control mt-2" placeholder="Notes..."
                                            name="notes[{{ $student->student->id }}][general]" value="{{ $general_note }}"> --}}
                                    </div>
                                </div>
                            @endforeach
                        </div>

                        <div class="d-grid">
                            <button type="submit" class="btn btn-primary"
                                onclick="return confirm('Are you sure to submit daily 5C records?')">
                                SUBMIT
                            </button>
                        </div>
                    </form>
                @endif
            </div>
        </div>
    </div>
    <script>
        document.querySelectorAll('.grade-selector input[type="radio"]').forEach(radio => {
            radio.addEventListener('click', function () {
                if (this.previousChecked) {
                    this.checked = false;
                }
                this.previousChecked = this.checked;
            });

            radio.addEventListener('change', function () {
                this.previousChecked = this.checked;
            });
        });
    </script>
@endsection