@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row">
        @include('layouts.left-menu')

        <div class="col-lg-10">
            @include('session-messages')

            <form method="POST">
                @csrf

                <table class="table mt-4">
                    <thead>
                        <tr>
                            @if($mode === 'certificate')
                            <th><input type="checkbox" id="selectAll"></th>
                            @endif
                            <th scope="col">#</th>
                            <th scope="col">@lang('localizationkeys.IdCardNumber')</th>
                            <th scope="col">@lang('localizationkeys.Name')</th>
                            {{-- <th scope="col">Last Name</th> --}}
                            <th scope="col">@lang('localizationkeys.PreviousClass')</th>
                            <th scope="col">@lang('localizationkeys.PreviousSecion')</th>
                            @if($mode === 'promote')
                            <th scope="col">@lang('localizationkeys.PromotingClass')</th>
                            <th scope="col">@lang('localizationkeys.PromotingSection')</th>
                            @endif
                            @if($mode === 'certificate')
                                <th scope="col">@lang('localizationkeys.Actions')</th>
                            @endif
                        </tr>
                    </thead>

                    <tbody>
                        @foreach ($students as $index => $item)
                            @php $student = $item->student; @endphp

                            @if($student)
                            
                            <tr>
                                @if($mode === 'certificate')
                                <td>
                                    <input type="checkbox"
                                        class="row-checkbox"
                                        value="{{ $student->id }}">
                                </td>
                                @endif
                                <td>{{ $index + 1 }}</td>

                                <td>
                                    <input type="text"
                                        name="id_card_number[{{ $index }}]"
                                        value="{{ $item->id_card_number }}"
                                        class="form-control">
                                </td>

                                <td>{{ $student->first_name }}</td>

                                <td>{{ $schoolClass->class_name }}</td>
                                <td>{{ $section->section_name }}</td>
                                @if($mode === 'promote')
                                <td>
                                    <select name="class_id[{{ $index }}]"
                                            onchange="getSections(this, {{ $index }})"
                                            class="form-select" required>
                                        <option disabled selected>Select class</option>
                                        @foreach ($school_classes as $c)
                                            <option value="{{ $c->id }}">{{ $c->class_name }}</option>
                                        @endforeach
                                    </select>
                                </td>

                                <td>
                                    <select name="section_id[{{ $index }}]"
                                            id="section{{ $index }}"
                                            class="form-select" required>
                                    </select>
                                </td>
                                @endif
                                 @if($mode === 'certificate')
                                <td>
                                    <a href="{{ route('student.profile', $student->id) }}"
                                       class="btn btn-sm btn-success">@lang('localizationkeys.Profile')</a>

                                    <a href="{{ route('promotions.previewCertificates', $student->id) }}"
                                       class="btn btn-sm btn-info">@lang('localizationkeys.Preview')</a>
                                </td>
                                @endif

                                <input type="hidden" name="student_id[{{ $index }}]" value="{{ $student->id }}">
                            </tr>
                            @endif
                        @endforeach
                    </tbody>
                </table>

                {{-- BUTTONS --}}
                @if($mode === 'promote')
                    <button type="submit"
                            formaction="{{ route('promotions.store') }}"
                            class="btn btn-primary">
                        @lang('localizationkeys.Promote')
                    </button>
                @endif

                @if($mode === 'certificate')
                    <button type="button"
                            id="generateBtn"
                            class="btn btn-success">
                        @lang('localizationkeys.GenerateCertificates')
                    </button>
                @endif
                
                {{-- <a href="{{ route('promotions.list', ['mode' => $mode]) }}"
                    class="btn btn-secondary">
                        @lang('localizationkeys.Back')
                </a> --}}
            </form>
        </div>
    </div>
</div>

<script>
function getSections(obj, index) {
    let class_id = obj.value;

    fetch("{{ route('get.sections.courses.by.classId') }}?class_id=" + class_id)
        .then(res => res.json())
        .then(data => {
            let select = document.getElementById('section' + index);
            select.innerHTML = '';

            data.sections.forEach(section => {
                let opt = new Option(section.section_name, section.id);
                select.add(opt);
            });
        });
}
document.addEventListener('DOMContentLoaded', function () {

    const generateBtn = document.getElementById('generateBtn');
    const selectAll = document.getElementById('selectAll');

    // SELECT ALL
    selectAll.addEventListener('click', function () {
        let checkboxes = document.querySelectorAll('.row-checkbox');
        checkboxes.forEach(cb => cb.checked = selectAll.checked);
    });

    // GENERATE CERTIFICATES
    generateBtn.addEventListener('click', function () {

        let selected = [...document.querySelectorAll('.row-checkbox:checked')]
                        .map(cb => cb.value);

        if (selected.length === 0) {
            alert('Please select at least one student');
            return;
        }

        fetch("{{ route('promotions.generateCertificates') }}", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "X-CSRF-TOKEN": "{{ csrf_token() }}"
            },
            body: JSON.stringify({ student_ids: selected })
        })
        .then(res => res.json())
        .then(data => {

            if (!data.success) {
                alert(data.message);
                return;
            }

            // AUTO DOWNLOAD
            data.files.forEach((file, index) => {
                setTimeout(() => {
                    let link = document.createElement('a');
                    link.href = '/storage/' + file;
                    link.download = '';
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                }, index * 300);
            });

            alert(data.message);
        })
        .catch(() => {
            alert('Error generating certificates');
        });
    });
});
</script>
@endsection