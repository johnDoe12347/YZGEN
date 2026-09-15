@php
    if (!function_exists('getDayName')) {
        function getDayName($weekday)
        {
            return match ($weekday) {
                1 => 'MONDAY',
                2 => 'TUESDAY',
                3 => 'WEDNESDAY',
                4 => 'THURSDAY',
                5 => 'FRIDAY',
                6 => 'SATURDAY',
                7 => 'SUNDAY',
                default => 'Noday',
            };
        }
    }
@endphp

@if(count($routines) > 0)
    <div class="bg-white border shadow-sm" style="font-size: 12px; overflow-x: auto;">
        <table class="table table-bordered text-center mb-0" style="min-width: 100%;">
            <tbody>
                @foreach($routines as $day => $courses)
                    <tr>
                        <th style="width: 120px; vertical-align: middle;">
                            {{ getDayName($day) }}
                        </th>
                        @php $courses = $courses->sortBy('start'); @endphp
                        @foreach($courses as $course)
                            <td style="min-width: 150px;">
                                <strong class="d-block">{{ $course->course->course_name ?? "N/A" }}</strong>
                                <div class="text-muted small">
                                    {{ date('h:iA', strtotime($course->start)) }} - {{ date('h:iA', strtotime($course->end)) }}
                                </div>
                                <div class="mt-1">
                                    <span class="badge bg-secondary">
                                        {{ $course->schoolClass->class_name ?? 'N/A' }}
                                    </span>
                                    @if($course->teacher)
                                        <span class="badge bg-success text-white">
                                            {{ $course->teacher->last_name }}
                                        </span>
                                    @endif
                                </div>

                            </td>
                        @endforeach
                    </tr>
                @endforeach
            </tbody>
        </table>
    </div>
@else
    <div class="p-3 bg-white border shadow-sm" style="max-width: 600px;">No class timetable available.</div>
@endif