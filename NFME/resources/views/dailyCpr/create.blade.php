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
                <div class="d-flex justify-content-between align-items-center flex-wrap mb-3">
                    <p class="fw-bold fs-4 mb-0">@lang('localizationkeys.Daily5Cs')</p>

                    {{-- Class & Date Filter --}}
                    <form method="GET" action="{{ route('daily-cpr.create') }}"
                        class="d-flex flex-wrap gap-3 align-items-end ">
                        <div class="mx-3">
                            <label for="class_id" class="form-label mx-5 mb-1">@lang('localizationkeys.SelectClass')</label>
                            <select name="class_id" id="class_id" class="form-select mx-5" onchange="this.form.submit()">
                                <option value="">@lang('localizationkeys.SelectClass')</option>
                                @foreach($school_classes as $school_class)
                                    <option value="{{ $school_class->id }}" {{ request('class_id') == $school_class->id ? 'selected' : '' }}>
                                        {{ $school_class->class_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>

                        <div class="mx-3">
                            <label for="recorded_date"
                                class="form-label mx-4 mb-1">@lang('localizationkeys.SelectDate')</label>
                            <input type="date" name="recorded_date" id="recorded_date" class="form-control mx-4"
                                value="{{ request('recorded_date', now()->toDateString()) }}" onchange="this.form.submit()">
                        </div>

                        <div class="d-flex align-items-end">
                            <a href="{{route('daily-cpr.index')}}" class="btn btn-outline-primary"><i
                                    class="fa-solid fa-list-ul"></i>@lang('localizationkeys.Daily5CList')</a>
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
                        <div class="table-responsive border bg-white-10 d-none d-md-block">
                            <div class="m-3 border rounded">
                                <table class="table table-hover">
                                    <thead
                                        style="position: sticky; top: 0; background-color:rgb(216, 228, 232) ; vertical-align:middle">
                                        <tr>
                                            <th>#</th>
                                            <th>@lang('localizationkeys.Students')</th>
                                            @foreach($assessment_criteria as $type)
                                                <th>{!! \Mews\Purifier\Facades\Purifier::clean($type->criteria_name) !!}</th>
                                            @endforeach
                                            {{-- <th>Notes</th> --}}
                                        </tr>
                                    </thead>
                                    <tbody>
                                        @foreach($students as $index => $student)
                                            <tr>
                                                <td>{{ $index + 1 }}</td>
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

                                                {{-- <td>
                                                    <input type="text" class="form-control"
                                                        name="notes[{{ $student->student->id }}]" value="{{ $note }}">
                                                </td> --}}
                                            </tr>
                                        @endforeach
                                    </tbody>
                                </table>
                                {{$students->appends(request()->query())->links()}}
                            </div>
                        </div>

                        <div class="mt-3 d-flex justify-content-end">
                            <button type="submit" class="btn btn-primary d-flex"
                                onclick="return confirm('Are you sure to save daily CPR records?')">
                                <i class="bi bi-check2"></i> @lang('localizationkeys.Save')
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