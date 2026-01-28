pipeline {
  agent {
    kubernetes {
      yaml """
apiVersion: v1
kind: Pod
spec:
  containers:
  - name: kaniko
    image: gcr.io/kaniko-project/executor:debug
    # These three lines are the fix:
    command: ["/busybox/cat"]
    tty: true
    imagePullPolicy: IfNotPresent
    volumeMounts:
    - name: docker-config
      mountPath: /kaniko/.docker
  volumes:
  - name: docker-config
    secret:
      secretName: dockerhub-creds
      items:
        - key: .dockerconfigjson
          path: config.json
"""
    }
  }

  stages {
    stage('Checkout Code') {
      steps {
        checkout scm
      }
    }

    stage('Build & Push Docker Image') {
      steps {
        container('kaniko') {
          // Use ${WORKSPACE} instead of $(pwd) for better reliability
          sh """
            /kaniko/executor \
              --context=${WORKSPACE} \
              --dockerfile=Dockerfile \
              --destination=mubashirjamy/googlebooks:${BUILD_NUMBER} \
              --destination=mubashirjamy/googlebooks:latest \
              --verbosity=info
          """
        }
      }
    }
  }
}
